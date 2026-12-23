using NUnit.Framework;
using Phase = GTFOBalance.JumpCycle.Phase;

namespace GTFOBalance.Tests;

internal class JumpCycleTests
{
    [TestCase(Phase.Jump)]
    [TestCase(Phase.Fall)]
    public void OnlyOneExtraPressUntilLanding(Phase second)
    {
        var cycle = new JumpCycle();
        for (int i = 0; i < 2; i++)
        {
            Assert.That(cycle.Advance(Phase.Ground, false), Is.False);
            Assert.That(cycle.Advance(Phase.Jump, true), Is.False);
            Assert.That(cycle.Advance(Phase.Jump, false), Is.False);
            Assert.That(cycle.Advance(second, true), Is.True);
            Assert.That(cycle.Advance(Phase.Jump, true), Is.False);
            Assert.That(cycle.Advance(Phase.Fall, true), Is.False);
        }
    }

    [Test]
    public void NoExtraJumpFromLedgeOrAfterInterruption()
    {
        var cycle = new JumpCycle();
        cycle.Advance(Phase.Ground, false);
        Assert.That(cycle.Advance(Phase.Fall, true), Is.False);
        cycle.Advance(Phase.Ground, false);
        cycle.Advance(Phase.Jump, true);
        cycle.Advance(Phase.Other, false);
        Assert.That(cycle.Advance(Phase.Fall, true), Is.False);
        cycle.Advance(Phase.Ground, false);
        cycle.Advance(Phase.Jump, true);
        cycle.Reset();
        Assert.That(cycle.Advance(Phase.Jump, true), Is.False);
    }

    [TestCase(50, 3)]
    [TestCase(100, 6)]
    [TestCase(150, 9)]
    public void UsesConfiguredTakeoffSpeed(int power, float expected) =>
        Assert.That(JumpCycle.Speed(6, power), Is.EqualTo(expected));

    [Test]
    public void SharedJumpSettingsRejectInvalidToggleAndStrength()
    {
        var host = new SharedLobby();
        host.Reset(200);
        host.Switch();
        var peer = new SharedLobby();
        int[] values = (int[])SliderInfo.min.Clone();
        var dirty = new bool[SharedLobby.N];
        dirty[SliderInfo.DoubleJump] = dirty[SliderInfo.JumpStrength] = true;
        var desired = Protocol.Read(peer, host.Encode(Protocol.Pack(values)), SliderInfo.min, SliderInfo.max)!;
        bool Apply() => host.Merge(peer.Edit(desired,dirty), values, SliderInfo.min, SliderInfo.max, true);
        desired[SliderInfo.DoubleJump] = 50;
        Assert.That(Apply(), Is.False);
        Assert.That(Protocol.Read(peer, host.Encode(Protocol.Pack(desired)), SliderInfo.min, SliderInfo.max), Is.Null);
        desired[SliderInfo.DoubleJump] = 100;
        desired[SliderInfo.JumpStrength] = 155;
        Assert.That(Apply(), Is.False);
        desired[SliderInfo.JumpStrength] = 135;
        Assert.That(Apply());
        Assert.That(Protocol.Read(peer, host.Encode(Protocol.Pack(values)), SliderInfo.min, SliderInfo.max), Is.EqualTo(desired));
    }
}
