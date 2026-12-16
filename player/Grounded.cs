using Godot;
using System;

public partial class Grounded : State
{
    public override State InitialChild()
        => SharedData.HasMoveInput ? CurrentHSM.Get<Move>() : CurrentHSM.Get<Idle>();

    public override void Animate()
        => Character.Playback.Travel(SharedData.IsCrouched ? "Crouch" : "Stance");
}
