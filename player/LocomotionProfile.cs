using Godot;

[GlobalClass]
public partial class LocomotionProfile : Resource
{
    [Export] public float WalkSpeed = 1f;
    [Export] public float SprintSpeed = 3f;
    [Export] public bool CanSprint = true;
    [Export] public float HitboxHeight = 1f;
    [Export] public float TurnThresholdDeg = 60f;
    
    public float TurnThreshold => Mathf.DegToRad(TurnThresholdDeg);
}
