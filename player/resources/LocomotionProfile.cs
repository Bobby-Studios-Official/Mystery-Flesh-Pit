using Godot;

[GlobalClass]
public partial class LocomotionProfile : Resource
{
    [Export] public float WalkSpeed = 1f;
    [Export] public float SprintSpeed = 3f;
    [Export] public float CrouchMultiplier = 0.5f;
    [Export] public bool CanSprint = true;
    [Export] public float HitboxHeight = 1.793f;
    [Export] public float TurnRate = 30f;
    [Export] public float TurnThresholdDeg = 30f; //when to start turning anim
    [Export] public float TurnToleranceDeg = 20f; //when to stop turning anim
    
    public float TurnThreshold => Mathf.DegToRad(TurnThresholdDeg);
    public float TurnTolerance => Mathf.DegToRad(TurnToleranceDeg);
}
