using Godot;

[GlobalClass]
public partial class CameraProfile : Resource
{
    [Export] public Vector2 ShoulderOffset = new Vector2(0.5f, 1.1f);

    [Export] public float PitchLowerLimitDeg = -70f;
    [Export] public float PitchUpperLimitDeg = 70f;

    [Export] public float LerpTime = 0.1f;

    //ui settings
    [Export] public float Sensitivity = 0.001f;
    [Export] public float Fov = 70f;
    [Export] public float ArmLength = 3f;
}
