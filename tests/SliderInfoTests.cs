using NUnit.Framework;

namespace GTFOBalance.Tests;

public class SliderInfoTests
{
    [Test]
    public void PlayerBounds()
    {
        Assert.That(SliderInfo.min.Take(5), Is.EqualTo(new[]{5,0,0,0,0}));
        Assert.That(SliderInfo.max.Take(5), Is.EqualTo(new[]{300,300,300,100,200}));
        Assert.That(SliderInfo.Help.Count, Is.EqualTo(SharedLobby.N));
        foreach (var row in SliderInfo.Help.Values)
        {
            Assert.That(row.Length, Is.EqualTo(5));
            Assert.That(row.All(t => !string.IsNullOrWhiteSpace(t)));
        }
    }

    [Test]
    public void LimitsRoundTripAsBothEditsAndSnapshots()
    {
        var host = new SharedLobby();
        host.Reset(100);
        host.Switch();
        var client = new SharedLobby();
        var values = (int[])SliderInfo.min.Clone();
        var dirty = Enumerable.Repeat(true, SharedLobby.N).ToArray();
        foreach (var next in new[]{SliderInfo.max, SliderInfo.min})
        {
            Assert.That(Protocol.Read(client, host.Encode(Protocol.Pack(values)), SliderInfo.min, SliderInfo.max), Is.EqualTo(values));
            Assert.That(host.Merge(client.Edit(next, dirty), values, SliderInfo.min, SliderInfo.max, true));
            Assert.That(values, Is.EqualTo(next));
        }
    }

    [TestCase(0,5)]
    [TestCase(5,14)]
    [TestCase(14, 34)]
    public void LockedPlayersCanInspectAllRows(int start, int end)
    {
        int row = -2;
        for (int i = start; i < end; i++)
        {
            row = MenuNavigation.Row(row, 1, start, end, false, false);
            Assert.That(row, Is.EqualTo(i));
        }
        Assert.That(MenuNavigation.Row(row, 1, start, end, false, false), Is.EqualTo(-2));
        Assert.That(MenuNavigation.Row(-2, -1, start, end, false, false), Is.EqualTo(end-1));
    }
}
