using Player;
using UnityEngine;
using State = Player.PlayerLocomotion.PLOC_State;
using Phase = GTFOBalance.JumpCycle.Phase;

namespace GTFOBalance;

internal static class DoubleJump
{
    private static readonly JumpCycle cycle = new();
    private static int strength;
    private static IntPtr owner;

    internal static void Configure(int[]? values)
    {
        cycle.Reset();
        owner = IntPtr.Zero;
        strength = values != null && values[SliderInfo.DoubleJump] == 100
            ? values[SliderInfo.JumpStrength] : 0;
    }

    internal static void Tick()
    {
        if (strength == 0) return;
        if (GameStateManager.CurrentStateName != eGameStateName.InLevel)
        {
            cycle.Reset();
            return;
        }

        var player = PlayerManager.GetLocalPlayerAgent();
        if (player == null || !player.IsLocallyOwned || player.Locomotion == null)
        {
            cycle.Reset();
            return;
        }
        if (owner != player.Pointer)
        {
            cycle.Reset();
            owner = player.Pointer;
        }

        var movement = player.Locomotion;
        var phase = movement.m_currentStateEnum switch
        {
            State.Stand or State.Run or State.Crouch or State.Land => Phase.Ground,
            State.Jump => Phase.Jump,
            State.Fall => Phase.Fall,
            _ => Phase.Other
        };
        bool pressed = (phase is Phase.Jump or Phase.Fall) &&
            InputMapper.GetButtonDown.Invoke(InputAction.Jump, player.InputFilter);
        if (!cycle.Advance(phase, pressed)) return;

        float speed = JumpCycle.Speed(player.PlayerData.jumpVelInitial, strength);
        if (phase == Phase.Fall) movement.ChangeState(State.Jump);
        var velocity = movement.VerticalVelocity;
        velocity.y = speed;
        movement.VerticalVelocity = velocity;
    }
}
