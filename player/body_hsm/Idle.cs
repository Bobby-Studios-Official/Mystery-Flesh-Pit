using Godot;
using System;

public partial class Idle : State
{
    [Export] public float Deceleration = 2.5f;
    [Export] public Vector2 AnimBlendPosition;

    public override State InitialChild()
        => Mathf.Abs(SharedData.YawError) > SharedData.Profile.TurnThreshold 
            ? CurrentHSM.Get<TurnInPlace>() 
            : CurrentHSM.Get<Still>();

    public override State CheckTransition()
        => SharedData.HasMoveInput ? CurrentHSM.Get<Move>() : null;

    public override void Update(double delta)
    {
        SharedData.DesiredVelocity = SharedData.Velocity.MoveToward(Vector3.Zero, Deceleration * (float)delta);
    }

    public override void Animate()
    {
        SharedData.BlendPosition = new Vector2(Mathf.Lerp(SharedData.BlendPosition.X, 0f, 0.1f), Mathf.Lerp(SharedData.BlendPosition.Y, 0f, 0.1f));
        Character.Tree.Set($"parameters/{(SharedData.IsCrouched ? "Crouch" : "Stance")}/blend_position", SharedData.BlendPosition);
    }
}
