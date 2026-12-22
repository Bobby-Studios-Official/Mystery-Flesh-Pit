using Godot;

public partial class Grounded : State
{
    string _animState;
    AnimationNodeStateMachinePlayback _playback;
    Vector3 _lastGroundVelocity;

    public override void Enter() 
        => _playback = (AnimationNodeStateMachinePlayback)Character.Tree.Get("parameters/playback");

    public override State InitialChild()
        => SharedData.HasMoveInput ? CurrentHSM.Get<Move>() : CurrentHSM.Get<Idle>();
    
    public override State CheckTransition()
    {
        SharedData.IsCrouched = SharedData.IsCrouchHeld && SharedData.IsGrounded;

        if (SharedData.IsJumpPressed && SharedData.IsGrounded)
        {
            SharedData.TakeoffVelocity = _lastGroundVelocity;
            return CurrentHSM.Get<JumpStart>();
        }
        if (!SharedData.IsGrounded)
            return CurrentHSM.Get<Fall>();
        return null;
    }

    public override void Update(double delta)
    {
        if (SharedData.IsGrounded)
            _lastGroundVelocity = SharedData.Velocity;
    }

    public override void Animate()
    {
        _animState = $"{
            (SharedData.IsCrouched ? "Crouch" : "Stance")}{
                (!SharedData.HasMoveInput && SharedData.Velocity.LengthSquared() < 0.01f ? "Idle" : "")}";
        _playback.Travel(_animState);
    }
}
