using NUnit.Framework;

namespace GTFOBalance.Tests;

public class ProtocolTests
{
    static int[] Fill(int value) => Enumerable.Repeat(value, SharedLobby.N).ToArray();

    [Test]
    public void AuthorityAndEditsRoundTripBetweenThreePeers()
    {
        var host = new SharedLobby();
        host.Reset(100);
        var a = new SharedLobby();
        var b = new SharedLobby();
        int[] values = Fill(100), min = Fill(0), max = Fill(500);
        values[12] = 500;
        host.Switch();
        var initial = host.Encode(Protocol.Pack(values));
        var one = Protocol.Read(a, initial, min, max)!;
        var two = Protocol.Read(b, initial, min, max)!;
        Assert.That(one, Is.EqualTo(values));
        var dirty = new bool[SharedLobby.N];
        dirty[0] = true;
        one[0] = 125;
        two[0] = 150;
        two[22] = 50;
        Assert.That(host.Merge(a.Edit(one, dirty), values, min, max, true));
        dirty[22] = true;
        Assert.That(host.Merge(b.Edit(two, dirty), values, min, max, true));
        Assert.That(values[0], Is.EqualTo(125));
        Assert.That(values[22], Is.EqualTo(50));
        var latest = host.Encode(Protocol.Pack(values));
        foreach (var peer in new[] {a,b})
        {
            var received = Protocol.Read(peer, latest, min, max)!;
            Assert.That(Protocol.Code(received), Is.EqualTo(Protocol.Code(values)));
            Assert.That(Protocol.Read(peer, initial, min, max), Is.Null);
        }
    }

    [Test]
    public void RejectsBadPayloadBeforeAdvancingRevision()
    {
        var host = new SharedLobby();
        host.Reset(500);
        var peer = new SharedLobby();
        var data = host.Encode(Protocol.Pack(Fill(100)));
        data[^1] = 255;
        Assert.That(Protocol.Read(peer, data, Fill(0), Fill(500)), Is.Null);
        Assert.That(Protocol.Read(peer, data[..^1], Fill(0), Fill(500)), Is.Null);
        Assert.That(peer.Revision, Is.Zero);
    }

    [TestCase(300,120,360)]
    [TestCase(3,50,2)]
    [TestCase(1,0,0)]
    public void RoundsWholeItems(int count, int multiplier, int expected) =>
        Assert.That(Protocol.Scale(count, multiplier), Is.EqualTo(expected));
}
