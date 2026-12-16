using Godot;

public partial class Shared : Node
{
    [Export] public Vector2 MoveDirection;
    [Export] public bool IsJumpPressed;
    [Export] public bool IsSprintHeld;
    [Export] public bool IsCrouchHeld;

    [Export] public Vector3 Velocity;
    [Export] public bool IsGrounded;

    [Export] public Vector3 DesiredVelocity;

    [Export] public LocomotionProfile Profile;
    [Export] public CharacterBody3D.MotionModeEnum Motion;
}
