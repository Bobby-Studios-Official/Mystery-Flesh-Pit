using Godot;

public partial class Player : CharacterBody3D
{
    [ExportCategory("Classes")]
    [Export] public Shared SharedData;
    [Export] public BodyHsm CurrentHsm;
    [Export] public CameraRig Camera;
    [ExportCategory("Scene Tree")]
    [Export] public AnimationTree Tree;
    [Export] public Node3D Pivot;
    [Export] public CollisionShape3D Collider;
    [ExportCategory("Resources")]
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

        var newRotation = Rotation;
        newRotation.Y = Mathf.LerpAngle(newRotation.Y, SharedData.DesiredBodyYaw, 0.1f);
        Rotation = newRotation;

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
        SharedData.BodyYaw = Rotation.Y;

        CurrentHsm.WriteAnimation();
    }

    public override void _Input(InputEvent @event)
    {
        foreach (StringName action in InputMap.GetActions())
        {
            if (@event.IsActionPressed(action))
                GD.Print(action);
        }
    }

    void SampleInput()
    {
        SharedData.MoveDirection = Input.GetVector("move_right", "move_left", "move_backward", "move_forward");
        SharedData.IsSprintHeld = Input.IsActionPressed("sprint");
        SharedData.IsCrouchHeld = Input.IsActionPressed("crouch");
        SharedData.IsJumpPressed = Input.IsActionJustPressed("jump");
        SharedData.CamYaw = Camera.Yaw;
    }
}
