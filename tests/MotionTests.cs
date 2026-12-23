using NUnit.Framework;

namespace GTFOBalance.Tests;

public class MotionTests
{
    [Test]
    public void SprintBonusRampsAndCaps()
    {
        Assert.That(Motion.Boost(0, 10), Is.EqualTo(1));
        Assert.That(Motion.Boost(200, 0), Is.EqualTo(1));
        Assert.That(Motion.Boost(200, 1.5f), Is.EqualTo(2));
        Assert.That(Motion.Boost(200, 4), Is.EqualTo(3));
    }

    [Test]
    public void GlideDecaysWithTimeAndCanBeDisabled()
    {
        Assert.That(Motion.Glide(0, .1f), Is.Zero);
        Assert.That(Motion.Glide(50, .1f), Is.LessThan(Motion.Glide(100, .1f)));
        Assert.That(MathF.Pow(Motion.Glide(100, 1f/60), 60),
            Is.EqualTo(Motion.Glide(100, 1)).Within(.00001f));
    }

    [Test]
    public void PreservesSingleStepsAcrossNetwork()
    {
        var host = new SharedLobby();
        host.Reset(50);
        var values = (int[])SliderInfo.min.Clone();
        values[SliderInfo.Vampirism] = 3;
        for (int i = 1; i <= 10; i++)
        {
            values[SliderInfo.JumpCount] = i;
            var packet = host.Encode(Protocol.Pack(values));
            Assert.That(Protocol.Read(new SharedLobby(), packet, SliderInfo.min, SliderInfo.max), Is.EqualTo(values));
        }
    }
}
