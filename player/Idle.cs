using Godot;
using System;

public partial class Idle : State
{
    [Export] public float Deceleration = 25f;
    [Export] public Vector2 AnimBlendPosition;

    public override State CheckTransition()
        => SharedData.HasMoveInput ? CurrentHSM.Get<Move>() : null;

    public override void Update(double delta)
        => SharedData.DesiredVelocity = SharedData.HorizontalVelocity.MoveToward(Vector3.Zero, Deceleration * (float)delta);

    public override void Animate()
    {
        SharedData.BlendPosition = new Vector2(Mathf.Lerp(SharedData.BlendPosition.X, 0f, 0.1f), Mathf.Lerp(SharedData.BlendPosition.Y, 0f, 0.1f));
        Character.Tree.Set($"parameters/{(SharedData.IsCrouched ? "Crouch" : "Stance")}/blend_position", SharedData.BlendPosition);
    }
}
