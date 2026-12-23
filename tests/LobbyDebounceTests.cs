using NUnit.Framework;
namespace GTFOBalance.Tests;

public class LobbyDebounceTests
{
    [Test]
    public void BurstCommitsOnceAfterLastEdit()
    {
        var d = new LobbyDebounce();
        d.Changed(1,true);
        d.Changed(1.25,true);
        Assert.That(d.Take(1.5,false),Is.False);
        Assert.That(d.Take(1.749,false),Is.False);
        Assert.That(d.Take(1.75,false),Is.True);
        Assert.That(d.Take(3,false),Is.False);
    }

    [Test]
    public void DragWaitsForRelease()
    {
        var d = new LobbyDebounce();
        d.Changed(1,true);
        Assert.That(d.Take(2,true),Is.False);
        Assert.That(d.Take(2,false),Is.True);
    }

    [Test]
    public void CloseOrEnterFlushesOnlyOnce()
    {
        var d = new LobbyDebounce();
        d.Changed(1,true);
        Assert.That(d.Take(1.1,true,true),Is.True);
        Assert.That(d.Take(2,false),Is.False);
    }

    [Test]
    public void RevertAndHostChangeCancel()
    {
        var d = new LobbyDebounce();
        d.Changed(1,true);
        d.Changed(1.2,false);
        Assert.That(d.Take(3,false,true),Is.False);
        d.Changed(4,true);
        d.Cancel();
        Assert.That(d.Take(5,false,true),Is.False);
    }
}
