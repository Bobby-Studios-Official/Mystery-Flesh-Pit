using Godot;
using System;
using System.Reflection.PortableExecutable;

public partial class Grounded : State
{
    String _animState;
    AnimationNodeStateMachinePlayback _playback;

    public override void Enter() 
        => _playback = (AnimationNodeStateMachinePlayback)Character.Tree.Get("parameters/playback");

    public override State InitialChild()
        => SharedData.HasMoveInput ? CurrentHSM.Get<Move>() : CurrentHSM.Get<Idle>();
    
    public override State CheckTransition()
    {
        if (!SharedData.IsGrounded)
            return CurrentHSM.Get<Fall>();
        return null;
    }

    public override void Animate()
    {
        _animState = $"{
            (SharedData.IsCrouched ? "Crouch" : "Stance")}{
                (!SharedData.HasMoveInput && SharedData.Velocity.LengthSquared() < 0.01f ? "Idle" : "")}";
        _playback.Travel(_animState);
    }
}
