using Godot;

public partial class Player : CharacterBody3D
{
    [Export] public Shared SharedData;
    [Export] public BodyHsm CurrentHsm;
    [Export] public AnimationTree Tree;
    [Export] public AnimationNodeStateMachinePlayback Playback; 
    [Export] public CollisionShape3D Collider;
    [Export] public Node3D Pivot;
    [Export] public LocomotionProfile Standing;
    [Export] public LocomotionProfile Crouching;

    public float Gravity { get; private set; }

    public override void _Ready()
    {
        Gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
        SharedData.Profile = Standing;
        CurrentHsm.Init(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        SampleInput();
        CurrentHsm.Update(delta);

        if (SharedData.DesiredBodyYaw is float yaw)
        {
            SharedData.PivotRotation = Pivot.Rotation with { Y = yaw };
            SharedData.PivotRotation.Y = Mathf.LerpAngle(Pivot.Rotation.Y, Mathf.Pi + SharedData.CamYaw, 0.05f);
        }

        switch (SharedData.Motion)
        {
            case CharacterBody3D.MotionModeEnum.Grounded:   //default
                Velocity = SharedData.DesiredVelocity;
                MoveAndSlide();
                break;
            case CharacterBody3D.MotionModeEnum.Floating:   //mantle
                break;
        }

        SharedData.Velocity = GetRealVelocity();
        SharedData.IsGrounded = IsOnFloor();
        SharedData.BodyYaw = SharedData.PivotRotation.Y;

        CurrentHsm.WriteAnimation();
    }

    void SampleInput()
    {
        SharedData.MoveDirection = Input.GetVector("move_right", "move_left", "move_backward", "move_forward");
        SharedData.IsSprintHeld = Input.IsActionPressed("sprint");
        SharedData.IsCrouchHeld = Input.IsActionPressed("crouch");
        SharedData.IsJumpPressed = Input.IsActionJustPressed("jump");
    }
}
