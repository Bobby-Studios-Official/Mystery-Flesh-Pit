using Godot;

public partial class CameraRig : Node3D
{
    [Export] public Player Target;
    [Export] public SpringArm3D CameraPivot;
    [Export] public Camera3D Camera;
    [Export] public CameraProfile DefaultProfile;

    public float Yaw => _yaw;
    public float Pitch => _pitch;
    float _yaw, _pitch;

    public override void _Ready()
    {
        TopLevel = true;
        Input.MouseMode = Input.MouseModeEnum.Captured;
        CameraPivot.AddExcludedObject(Target.GetRid());
        _yaw = Target.Rotation.Y;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
            SetRotation(mouseMotion.Relative * DefaultProfile.Sensitivity);
    }

    void SetRotation(Vector2 relativeMotion)
    {
        _yaw -= relativeMotion.X;
        _pitch = Mathf.Clamp(_pitch - relativeMotion.Y, 
            Mathf.DegToRad(DefaultProfile.PitchLowerLimitDeg), Mathf.DegToRad(DefaultProfile.PitchUpperLimitDeg));
    }

    public override void _PhysicsProcess(double delta)
    {
        GlobalPosition = Target.GetGlobalTransformInterpolated().Origin;
        Rotation = new Vector3(0f, _yaw, 0f);
        CameraPivot.Rotation = new Vector3(_pitch, 0f, 0f);
        CameraPivot.Position = new Vector3(DefaultProfile.ShoulderOffset.X, DefaultProfile.ShoulderOffset.Y, 0f);
    }
}
