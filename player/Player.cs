using Godot;
using System;

public partial class Player : CharacterBody3D
{
    [Export] public Shared SharedData;
    [Export] public BodyHsm currentHsm;
    [Export] public AnimationTree Tree;
    [Export] public CollisionShape3D Collider;
    [Export] public LocomotionProfile Standing;
    [Export] public LocomotionProfile Crouching;

    public float Gravity { get; private set; }

    public override void _Ready()
    {
        Gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
        SharedData.Profile = Standing;
        currentHsm.Init(this);
    }

    public override void _PhysicsProcess(double delta)
    {
        SampleInput();
        currentHsm.Update(delta);

        switch (SharedData.Motion)
        {
            case CharacterBody3D.MotionModeEnum.Grounded:   //default
                Velocity = SharedData.DesiredVelocity;
                MoveAndSlide();
                break;
            case CharacterBody3D.MotionModeEnum.Floating:   //mantle
                break;
        }
    }

    void SampleInput()
    {
        SharedData.MoveDirection = Input.GetVector("move_left", "move_right", "move_back", "move_forward");
        SharedData.IsSprintHeld = Input.IsActionPressed("sprint");
        SharedData.IsCrouchHeld = Input.IsActionPressed("crouch");
        SharedData.IsJumpPressed = Input.IsActionJustPressed("jump");
    }
}
