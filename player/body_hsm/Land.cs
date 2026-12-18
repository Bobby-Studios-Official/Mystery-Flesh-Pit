using Godot;

public partial class Land : State
{
    [Export] public float HardImpactSpeed = 7f;
    [Export] public float NormalDuration = 0.8f;
    [Export] public float HardDuration = 1.2f;
    [Export] public float Damping = 2.5f;

    bool _hard;
    float _timer;

    public override void Enter()
    {
        _hard = SharedData.ImpactSpeed > HardImpactSpeed;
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
        var damp = Damping * (_hard ? 20f : 1f) * (float)delta;
        SharedData.DesiredVelocity = SharedData.HorizontalVelocity.MoveToward(Vector3.Zero, damp);
    }

    public override void Animate()
    {
        Character.Tree.Set($"parameters/Airborne/Transition/transition_request", 
            _hard ? "land_hard" : "land_normal");
    }
}
