//TODO: implement directional jump after getting anims, add air control
using Godot;

public partial class Airborne : State
{
    [Export] public float Acceleration = 2.5f;

    public float PeakFallSpeed { get; private set; }

    AnimationNodeStateMachinePlayback _playback;

    public override State InitialChild() => CurrentHSM.Get<Fall>();

    public override void Enter()
    {
        SharedData.DesiredVelocity = SharedData.TakeoffVelocity;
        PeakFallSpeed = 0f;
        _playback = (AnimationNodeStateMachinePlayback)Character.Tree.Get("parameters/playback");
    }

    public override State CheckTransition()
    {
        if (SharedData.IsGrounded && SharedData.DesiredVelocity.Y <= 0f
            && !SharedData.IsJumping)
        {
            SharedData.ImpactSpeed = PeakFallSpeed;
            return CurrentHSM.Get<Land>();
        }
        return null;
    }

    public override void Update(double delta)
    {
        SharedData.DesiredVelocity = SharedData.Velocity.MoveToward(SharedData.TakeoffVelocity, 
            Acceleration * (float)delta); //falling edge of parabola
        var newVelocity = SharedData.DesiredVelocity;
        newVelocity.Y -= Character.Gravity * (float)delta;
        SharedData.DesiredVelocity = newVelocity;

        PeakFallSpeed = Mathf.Max(PeakFallSpeed, -newVelocity.Y);
    }

    public override void Animate()
        => _playback.Travel("Airborne");
}
