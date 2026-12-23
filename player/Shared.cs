using Godot;

//IMPORTANT: GROUP SHARED DATA IN RESPECTIVE FIELDS
//this avoids very big headaches when debugging so u can lowkey just start farting and stuff with the extra time youll save
//
//fields are written in chronological order with top being just after player input and bottom being just before state transition
public partial class Shared : Node
{
    //input
    [Export] public Vector2 MoveDirection;
    [Export] public Vector3 PivotRotation; //store in variable to access readonly Pivot.Rotation
    [Export] public bool IsJumpPressed;
    [Export] public bool IsSprintHeld;
    [Export] public bool IsCrouchHeld;
    [Export] public float CamYaw;

    //post physics character
    [Export] public Vector3 Velocity;
    [Export] public bool IsGrounded;
    [Export] public float BodyYaw;

    //post physics targets for next tick
    [Export] public Vector3 DesiredVelocity;
    [Export] public CharacterBody3D.MotionModeEnum Motion;
    [Export] public Vector2 BlendPosition;
    [Export] public float DesiredBodyYaw;

    //pre-handoff modifiers
    [Export] public LocomotionProfile Profile;
    [Export] public bool IsCrouched;
    [Export] public float SpeedMultiplier = 1f;
    [Export] public bool IsSprintAllowed = true;
    [Export] public bool IsJumping;

    //pre-transition parameters
    public float PeakFallSpeed;
    public Vector3 TakeoffVelocity;

    public bool HasMoveInput => MoveDirection.LengthSquared() > 0.04f;
    public Vector3 HorizontalVelocity => new(MoveDirection.X, 0f, MoveDirection.Y);
    public float YawError => Mathf.Wrap(Mathf.Pi + CamYaw - BodyYaw, -Mathf.Pi, Mathf.Pi);
}
