using Godot;

public partial class JumpStart : State
{
    [Export] public float JumpImpulse = 5f;

    float _impulseDelay;
    float _timer;
    bool _fired;

    public override void Enter()
    {
        //_impulseDelay = (float)Character.Tree.GetAnimation("ranger_jump_start").Length - 0.05f;
        _impulseDelay = 0f;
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
    }

    /*
    public override State CheckTransition()
        => _fired && (SharedData.DesiredVelocity.Y <= 0f) ? CurrentHSM.Get<Fall>() : null;
    */
    
    public override void Animate()
    {
        Character.Tree.Set($"parameters/Airborne/jump_start/blend_position", SharedData.BlendPosition);
        Character.Tree.Set($"parameters/Airborne/Transition/transition_request", "jump_start");
    }
}
