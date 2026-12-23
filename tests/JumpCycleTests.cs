using NUnit.Framework;
using Phase = GTFOBalance.JumpCycle.Phase;

namespace GTFOBalance.Tests;

internal class JumpCycleTests
{
    [TestCase(1)]
    [TestCase(3)]
    [TestCase(10)]
    public void JumpBudgetResetsOnlyAfterLanding(int count)
    {
        var cycle = new JumpCycle { TotalJumps = count };
        for (int start = 0; start <= 20; start += 20)
        {
            cycle.Advance(Phase.Ground, true, true, start);
            cycle.Advance(Phase.Jump, false, false, start + .05f);
            for (int i = 1; i <= count; i++)
            {
                Assert.That(cycle.Advance(Phase.Fall, true, true, start + i), Is.EqualTo(i < count));
                cycle.Advance(Phase.Jump, false, false, start + i + .1f);
            }
        }
    }

    [TestCase(Phase.Jump)]
    [TestCase(Phase.Fall)]
    public void OnlyOneExtraPressUntilLanding(Phase second)
    {
        var cycle = new JumpCycle();
        for (int i = 0; i < 2; i++)
        {
            Assert.That(cycle.Advance(Phase.Ground, false, false, i), Is.False);
            Assert.That(cycle.Advance(Phase.Jump, true, true, i + .01f), Is.False);
            Assert.That(cycle.Advance(Phase.Jump, false, false, i + .05f), Is.False);
            Assert.That(cycle.Advance(second, true, true, i + .2f), Is.True);
            cycle.Advance(Phase.Jump, false, false, i + .3f);
            Assert.That(cycle.Advance(Phase.Fall, true, true, i + .4f), Is.False);
        }
    }

    [Test]
    public void NoExtraJumpFromLedgeOrAfterInterruption()
    {
        var cycle = new JumpCycle();
        cycle.Advance(Phase.Ground, false, false, 0);
        Assert.That(cycle.Advance(Phase.Fall, true, true, .1f), Is.False);
        cycle.Advance(Phase.Ground, false, false, 1);
        cycle.Advance(Phase.Jump, true, true, 1.1f);
        cycle.Advance(Phase.Other, false, false, 1.2f);
        Assert.That(cycle.Advance(Phase.Fall, true, true, 1.3f), Is.False);
        cycle.Advance(Phase.Ground, false, false, 2);
        cycle.Advance(Phase.Jump, true, true, 2.1f);
        cycle.Reset();
        Assert.That(cycle.Advance(Phase.Jump, true, true, 2.3f), Is.False);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void RapidSecondTapAroundTakeoffIsBuffered(bool beforeTransition)
    {
        var cycle = new JumpCycle();
        cycle.Advance(Phase.Ground, true, true, 0);
        cycle.Advance(Phase.Ground, false, false, .02f);
        Assert.That(cycle.Advance(beforeTransition ? Phase.Ground : Phase.Jump, true, true, .04f), Is.False);
        Assert.That(cycle.Advance(Phase.Jump, false, false, .06f), Is.False);
        Assert.That(cycle.Advance(Phase.Jump, false, false, .17f), Is.True);
        Assert.That(cycle.Advance(Phase.Fall, true, true, .4f), Is.False);
    }

    [Test]
    public void HeldThroughTakeoffIsNotASecondPress()
    {
        var cycle = new JumpCycle();
        cycle.Advance(Phase.Ground, true, true, 0);
        cycle.Advance(Phase.Jump, false, true, .01f);
        Assert.That(cycle.Advance(Phase.Jump, false, true, .2f), Is.False);
        Assert.That(cycle.Advance(Phase.Fall, false, true, .4f), Is.False);
    }

    [Test]
    public void EarlyTapSurvivesReleaseAndTransitionToFall()
    {
        var cycle = new JumpCycle();
        cycle.Advance(Phase.Ground, false, false, 0);
        cycle.Advance(Phase.Jump, true, true, .01f);
        cycle.Advance(Phase.Jump, false, false, .02f);
        Assert.That(cycle.Advance(Phase.Jump, true, false, .05f), Is.False);
        Assert.That(cycle.Advance(Phase.Fall, false, false, .08f), Is.True);
    }

    [Test]
    public void RecoverWhenJumpPhaseWasBetweenFrames()
    {
        var cycle = new JumpCycle();
        cycle.Advance(Phase.Ground, true, true, 0);
        cycle.Advance(Phase.Fall, false, false, .1f, true);
        Assert.That(cycle.Advance(Phase.Fall, false, true, .2f), Is.True);
    }

    [Test]
    public void FreshPressCountsEvenIfReleaseWasBetweenSamples()
    {
        var cycle = new JumpCycle();
        cycle.Advance(Phase.Ground, false, false, 0);
        cycle.Advance(Phase.Jump, true, true, .01f);
        Assert.That(cycle.Advance(Phase.Jump, true, true, .2f), Is.True);
    }

    [TestCase(50, 3)]
    [TestCase(100, 6)]
    [TestCase(150, 9)]
    public void UsesConfiguredTakeoffSpeed(int power, float expected) =>
        Assert.That(JumpCycle.Speed(6, power), Is.EqualTo(expected));

    [Test]
    public void SharedJumpSettingsRejectInvalidCountAndStrength()
    {
        var host = new SharedLobby();
        host.Reset(200);
        host.Switch();
        var peer = new SharedLobby();
        int[] values = (int[])SliderInfo.min.Clone();
        var dirty = new bool[SharedLobby.N];
        dirty[SliderInfo.JumpCount] = dirty[SliderInfo.JumpStrength] = true;
        var desired = Protocol.Read(peer, host.Encode(Protocol.Pack(values)), SliderInfo.min, SliderInfo.max)!;
        bool Apply() => host.Merge(peer.Edit(desired,dirty), values, SliderInfo.min, SliderInfo.max, true);
        desired[SliderInfo.JumpCount] = 11;
        Assert.That(Apply(), Is.False);
        Assert.That(Protocol.Read(peer, host.Encode(Protocol.Pack(desired)), SliderInfo.min, SliderInfo.max), Is.Null);
        desired[SliderInfo.JumpCount] = 7;
        desired[SliderInfo.JumpStrength] = 155;
        Assert.That(Apply(), Is.False);
        desired[SliderInfo.JumpStrength] = 135;
        Assert.That(Apply());
        Assert.That(Protocol.Read(peer, host.Encode(Protocol.Pack(values)), SliderInfo.min, SliderInfo.max), Is.EqualTo(desired));
    }
}
