using Godot;

public partial class Grounded : State
{
    [Export] public float LedgeLeniency = 0.1f;
    [Export] public float JumpCooldown = 0.2f; //anti-spam for jump

    float _timeSinceGrounded;
    float _timeSinceLand;
    string _animState;
    AnimationNodeStateMachinePlayback _playback;
    Vector3 _lastGroundVelocity;

    public override void Enter()
    {
        _timeSinceGrounded = 0f;
        _timeSinceLand = 0f;
        _playback = (AnimationNodeStateMachinePlayback)Character.Tree.Get("parameters/playback");
    }

    public override State InitialChild()
        => SharedData.HasMoveInput ? CurrentHSM.Get<Move>() : CurrentHSM.Get<Idle>();
    
    public override State CheckTransition()
    {
        if (SharedData.IsJumpPressed && SharedData.IsGrounded
            && _timeSinceLand >= JumpCooldown
            && (!SharedData.IsCrouched || Character.CeilingClear()))
        {
            SharedData.TakeoffVelocity = _lastGroundVelocity;
            return CurrentHSM.Get<JumpStart>();
        }
        if (!SharedData.IsGrounded && _timeSinceGrounded > LedgeLeniency)
            return CurrentHSM.Get<Fall>();
        return null;
    }

    public override void Update(double delta)
    {
        var shouldCrouch = SharedData.IsCrouchHeld || (SharedData.IsCrouched && !Character.CeilingClear());
        if (shouldCrouch != SharedData.IsCrouched) Character.SetStance(shouldCrouch);

        if (SharedData.IsGrounded)
        {
            _lastGroundVelocity = SharedData.Velocity;
            _timeSinceLand += (float)delta;
            _timeSinceGrounded = 0f;
        }
        else
            _timeSinceGrounded += (float)delta;
    }

    public override void Animate()
    {
        _animState = $"{
            (SharedData.IsCrouched ? "Crouch" : "Stance")}{
                (!SharedData.HasMoveInput && SharedData.Velocity.LengthSquared() < 0.01f ? "Idle" : "")}";
        _playback.Travel(_animState);
    }
}
