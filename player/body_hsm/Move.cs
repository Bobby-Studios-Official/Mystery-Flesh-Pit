//TODO: dynamic lerp speed proportional to largest change in blend position per input direction

using Godot;

public partial class Move : State
{
    public override State CheckTransition()
        => !SharedData.HasMoveInput && SharedData.HorizontalVelocity.LengthSquared() < 0.01f 
            ? CurrentHSM.Get<Idle>() 
            : null;
    
    public override void Update(double delta)
    {
        var profile = SharedData.Profile;
        var input = SharedData.MoveDirection;

        var sprint = SharedData.IsSprintHeld && SharedData.IsSprintAllowed && profile.CanSprint && !SharedData.IsCrouched;
        var speed = (sprint ? profile.SprintSpeed : profile.WalkSpeed 
            * (SharedData.IsCrouched ? profile.CrouchMultiplier : 1f)) * SharedData.SpeedMultiplier;

        var horizontalVelocity = SharedData.HorizontalVelocity;
        horizontalVelocity = horizontalVelocity.Normalized() * speed;

        SharedData.DesiredVelocity = horizontalVelocity.Rotated(Vector3.Up, Mathf.Pi + SharedData.CamYaw);
        SharedData.DesiredBodyYaw = Mathf.Pi + SharedData.CamYaw;
    }

    public override void Animate()
    {
        var clampedVelocity = new Vector3(Mathf.Clamp(SharedData.Velocity.X, -2f, 2f), 0f, Mathf.Clamp(SharedData.Velocity.Z, -2f, 2f));
        var localVelocity = Character.GlobalBasis.Inverse() * clampedVelocity;
        var targetBlendPosition = new Vector2(-localVelocity.X, localVelocity.Z) / SharedData.Profile.WalkSpeed;

        var l1Norm = Mathf.Abs(targetBlendPosition.X) + Mathf.Abs(targetBlendPosition.Y);
        if (l1Norm > 1e-4f)
            targetBlendPosition *= targetBlendPosition.Length() / l1Norm;
        else
            targetBlendPosition = Vector2.Zero;

        SharedData.BlendPosition = new Vector2(Mathf.Lerp(SharedData.BlendPosition.X, targetBlendPosition.X, 0.1f),
            Mathf.Lerp(SharedData.BlendPosition.Y, targetBlendPosition.Y, 0.1f));

        Character.Tree.Set($"parameters/{(SharedData.IsCrouched ? "Crouch" : "Stance")}/blend_position", SharedData.BlendPosition);
    }
}
