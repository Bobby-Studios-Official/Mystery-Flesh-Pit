using Godot;
using System;

public partial class Character : CharacterBody3D
{
	[ExportCategory("config")]
	[Export]
	public int movementSpeed = 12;

	private SpringArm3D _cameraPivot;
	private Node3D _characterPivot;
    private AnimationTree _animationTree;
    private AnimationNodeStateMachinePlayback _stateMachine;

	private Vector3 _inputDirection = Vector3.Zero;
	private Vector3 _newRotation = Vector3.Zero;
    private Vector3 _movementDirection = Vector3.Zero;

    private Vector2 _blendAmount = Vector2.Zero;
    private Vector2 _cameraDirection = Vector2.Zero;

    private const float LERP_TIME = 5.0f;
    private float deltaLerp = LERP_TIME;
    private float _rotateBlendAmount = 0.0f;
    private float _blendRadius = 0.0f;
    private bool isMoving = false;

	public override void _Ready()
	{
        Input.MouseMode = Input.MouseModeEnum.Captured;

		_cameraPivot = GetNode<SpringArm3D>("%CameraPivot");
		_characterPivot = GetNode<Node3D>("%Pivot");
        _animationTree = GetNode<AnimationTree>("%AnimationTree");
        _stateMachine = (AnimationNodeStateMachinePlayback)_animationTree.Get("parameters/playback");
	}

    public override void _Process(double delta)
    {
        deltaLerp = LERP_TIME * (float)delta;

        _stateMachine.Travel(isMoving ? "Base" : "IdleRotate");
        _rotateBlendAmount = Mathf.Lerp(_rotateBlendAmount, _cameraDirection.X, deltaLerp);

        //theres probably a better way to do this but vector math gives me a headache so enjoy this mess
        _blendRadius = Mathf.Lerp(_blendRadius, isMoving ? 1.0f : 0.0f, deltaLerp * 3.0f);
        _blendAmount.X = Mathf.Lerp(_blendAmount.X, 
            _blendRadius * Mathf.Cos(Mathf.Atan2(_inputDirection.Z, _inputDirection.X)) / 
                (Mathf.Abs(Mathf.Cos(Mathf.Atan2(_inputDirection.Z, _inputDirection.X))) + Mathf.Abs(Mathf.Sin(Mathf.Atan2(_inputDirection.Z, _inputDirection.X)))),
            deltaLerp);
        _blendAmount.Y = Mathf.Lerp(
            _blendAmount.Y,
            -_blendRadius * Mathf.Sin(Mathf.Atan2(_inputDirection.Z, _inputDirection.X)) / 
                (Mathf.Abs(Mathf.Cos(Mathf.Atan2(_inputDirection.Z, _inputDirection.X))) + Mathf.Abs(Mathf.Sin(Mathf.Atan2(_inputDirection.Z, _inputDirection.X)))),
            deltaLerp);
        
		_animationTree.Set("parameters/Base/blend_position", _blendAmount);
        _animationTree.Set("parameters/IdleRotate/blend_position", _rotateBlendAmount);

        _cameraDirection = Vector2.Zero;
    }

	public override void _PhysicsProcess(double delta)
	{
        _inputDirection.X = Input.GetActionStrength("move_right") - Input.GetActionStrength("move_left");
        _inputDirection.Z = Input.GetActionStrength("move_backward") - Input.GetActionStrength("move_forward");
        _inputDirection = _inputDirection.Normalized() * movementSpeed;

        if (!IsOnFloor())
        {
            _inputDirection.Y -= 9.8f * Mathf.Pow((float)delta, 2);
        }

        //separate movement and input direction vectors for animation
        _movementDirection = _inputDirection.Rotated(Vector3.Up, _cameraPivot.Rotation.Y);
        Velocity = _movementDirection;

        _newRotation = _characterPivot.Rotation;
        _newRotation.Y = Mathf.LerpAngle(_characterPivot.Rotation.Y, Mathf.Pi + _cameraPivot.Rotation.Y, 0.05f);
        _characterPivot.Rotation = _newRotation;

        MoveAndSlide();
        isMoving = !GetRealVelocity().IsZeroApprox();
	}

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
        {
            Vector3 newRotation = _cameraPivot.Rotation;
			newRotation.X -= mouseMotion.Relative.Y * 0.005f;
			newRotation.X = Mathf.Clamp(newRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
			newRotation.Y -= mouseMotion.Relative.X * 0.005f;

			_cameraPivot.Rotation = _cameraPivot.Rotation.Lerp(newRotation, 0.1f);

            _cameraDirection = mouseMotion.Relative.Normalized();
        }
    }
}