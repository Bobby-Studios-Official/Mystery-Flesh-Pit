//TODO: implement directional jump after getting anims, remove deceleration before jumping
using Godot;

public partial class JumpStart : State
{
    [Export] public float JumpImpulse = 3f;
    [Export] public float Deceleration = 2.5f;

    float _impulseDelay;
    float _timer;
    bool _fired;

    public override void Enter()
    {
        _impulseDelay = (float)Character.Tree.GetAnimation("ranger_jump_start").Length - 0.05f;
        _timer = 0f;
        _fired = false;
    }

    public override void Update(double delta)
    {
        _timer += (float)delta;
        SharedData.IsJumping = !_fired || (_timer < _impulseDelay + 0.05f);
        if (!_fired && (_timer >= _impulseDelay))
        {
            _fired = true;
            var newVelocity = SharedData.TakeoffVelocity;
            newVelocity.Y = JumpImpulse;
            SharedData.DesiredVelocity = newVelocity;
        }
        else 
        { 
            SharedData.DesiredVelocity = SharedData.Velocity.MoveToward(Vector3.Zero, Deceleration * (float)delta);
        }
    }

    public override State CheckTransition()
        => _fired && (SharedData.DesiredVelocity.Y <= 0f) ? CurrentHSM.Get<Fall>() : null;
    
    public override void Animate()
        => Character.Tree.Set($"parameters/Airborne/Transition/transition_request", "jump");
}
