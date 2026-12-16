using Godot;

[GlobalClass]
public partial class LocomotionProfile : Resource
{
    [Export] public float WalkSpeed = 2f;
    [Export] public float SprintSpeed = 5f;
    [Export] public bool CanSprint = true;
    [Export] public float HitboxHeight = 1f;
}
