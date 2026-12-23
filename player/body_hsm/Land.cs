using Godot;

public partial class Land : State
{
    [Export] public float HardImpactSpeed = 7f;
    [Export] public float NormalDuration = 0.3f;
    [Export] public float HardDuration = 1.2f;
    [Export] public float Damping = 20f;

    bool _hard;
    float _timer;

    public override void Enter()
    {
        _hard = SharedData.PeakFallSpeed > HardImpactSpeed;
        _timer = 0f;
    }

    public override State CheckTransition()
    {
        var done = _timer >= (_hard ? HardDuration : NormalDuration);
        var cancel = !_hard && _timer > 0.1f && SharedData.HasMoveInput;
        return done || cancel ? CurrentHSM.Get<Grounded>() : null;
    }

    public override void Update(double delta)
    {
        _timer += (float)delta;
        if (_hard)
            SharedData.DesiredVelocity = SharedData.HorizontalVelocity.MoveToward(Vector3.Zero, Damping);
    }

    public override void Animate()
    {
        Character.Tree.Set($"parameters/Airborne/jump_end/blend_position", SharedData.BlendPosition);
        Character.Tree.Set($"parameters/Airborne/Transition/transition_request", $"jump_end{(_hard ? "_hard" : "")}");
    }
}
