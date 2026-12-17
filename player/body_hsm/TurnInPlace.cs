using Godot;

public partial class TurnInPlace : State
{
    int _dir;

    public override void Enter() => _dir = Mathf.Sign(SharedData.YawError);

    public override State CheckTransition()
        => Mathf.Abs(SharedData.YawError) < SharedData.Profile.TurnTolerance ? CurrentHSM.Get<Still>() : null;

    public override void Update(double delta)
    {
        var step = SharedData.Profile.TurnRate * (float)delta;
        SharedData.DesiredBodyYaw = SharedData.BodyYaw + Mathf.Clamp(SharedData.YawError, -step, step);
    }

    public override void Animate()
    {
        Character.Tree.Set($"parameters/{(SharedData.IsCrouched ? "Crouch" : "Stance")}Idle/Transition/transition_request", 
            _dir >= 0 ? "turn_left" : "turn_right");
    }
}
