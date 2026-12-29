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
    [Export] public ShapeCast3D CeilingCheck;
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

    void SampleInput()
    {
        SharedData.MoveDirection = Input.GetVector("move_right", "move_left", "move_backward", "move_forward");
        SharedData.IsSprintHeld = Input.IsActionPressed("sprint");
        SharedData.IsCrouchHeld = Input.IsActionPressed("crouch");
        SharedData.IsJumpPressed = Input.IsActionJustPressed("jump");
        SharedData.CamYaw = Camera.Yaw;
    }

    //helper functions

    public bool CeilingClear()
    {
        CeilingCheck.ForceShapecastUpdate();
        return !CeilingCheck.IsColliding();
    }

    public void SetStance(bool crouch)
    {
        SharedData.IsCrouched = crouch;
        SharedData.Profile = crouch ? Crouching : Standing;
        var capsule = (CapsuleShape3D)Collider.Shape;
        capsule.Height = SharedData.Profile.HitboxHeight;
        Collider.Position = new Vector3(0, capsule.Height * 0.5f, 0);
    }
}
