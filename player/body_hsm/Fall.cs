using Godot;

public partial class Fall : State
{
    public override void Animate()
    {
        Character.Tree.Set($"parameters/Airborne/fall/blend_position", SharedData.BlendPosition);
        Character.Tree.Set($"parameters/Airborne/Transition/transition_request", "fall");
    }
}
