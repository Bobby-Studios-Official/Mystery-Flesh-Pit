using Godot;

public partial class Still : State
{
    public override State CheckTransition()
        => Mathf.Abs(SharedData.YawError) > SharedData.Profile.TurnThreshold ? CurrentHSM.Get<TurnInPlace>() : null;

    public override void Animate()
        => Character.Tree.Set($"parameters/{(SharedData.IsCrouched ? "Crouch" : "Stance")}Idle/Transition/transition_request", 
            "idle");
}
