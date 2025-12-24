using Godot;

public partial class Player : CharacterBody3D
{
	[ExportGroup("Movement")]
	[Export] public float Speed = 5.0f;
	[Export] public float SprintMultiplier = 1.5f;
	[Export] public float JumpVelocity = 4.5f;

	[ExportGroup("Camera")]
	[Export] public float MouseSensitivity = 0.002f;
	[Export] public float MinLookAngle = -89.0f;
	[Export] public float MaxLookAngle = 89.0f;

	[ExportGroup("Interaction")]
	[Export] public float InteractionRange = 3.0f;

	private Camera3D _camera;
	private Hud _hud;
	private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
	private float _cameraPitch = 0.0f;
	private Vector2 _mouseMotion = Vector2.Zero;
	private IInteractable _currentInteractable;

	public override void _Ready()
	{
		_camera = GetNode<Camera3D>("Camera3D");
		Input.MouseMode = Input.MouseModeEnum.Captured;

		_hud = GetNode<Hud>("/root/Hud");
		if (_hud != null)
		{
			_hud.SetPlayer(this);
		}
		else
		{
			GD.PrintErr("HUD autoload not found!");
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			_mouseMotion = mouseMotion.Relative;
		}

		if (@event.IsActionPressed("ui_cancel"))
		{
			Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
					? Input.MouseModeEnum.Visible
					: Input.MouseModeEnum.Captured;
		}

		// Interaction input
		if (@event.IsActionPressed("interact") && _currentInteractable != null)
		{
			_currentInteractable.Interact(this);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		HandleMouseLook();
		HandleMovement(delta);
		CheckForInteractable();
	}

	private void HandleMouseLook()
	{
		if (_mouseMotion != Vector2.Zero)
		{
			RotateY(-_mouseMotion.X * MouseSensitivity);

			_cameraPitch -= _mouseMotion.Y * MouseSensitivity;
			_cameraPitch = Mathf.Clamp(_cameraPitch, Mathf.DegToRad(MinLookAngle), Mathf.DegToRad(MaxLookAngle));
			_camera.Rotation = new Vector3(_cameraPitch, 0, 0);

			_mouseMotion = Vector2.Zero;
		}
	}

	private void HandleMovement(double delta)
	{
		Vector3 velocity = Velocity;

		if (!IsOnFloor())
			velocity.Y -= _gravity * (float)delta;

		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
			velocity.Y = JumpVelocity;

		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

		float currentSpeed = Input.IsActionPressed("sprint") ? Speed * SprintMultiplier : Speed;

		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * currentSpeed;
			velocity.Z = direction.Z * currentSpeed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, currentSpeed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, currentSpeed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	private void CheckForInteractable()
	{
		// Raycast from camera center
		PhysicsDirectSpaceState3D spaceState = GetWorld3D().DirectSpaceState;
		Vector3 rayOrigin = _camera.GlobalPosition;
		Vector3 rayEnd = rayOrigin + (-_camera.GlobalTransform.Basis.Z * InteractionRange);

		PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd);
		query.CollideWithAreas = true;
		query.CollideWithBodies = true;

		Godot.Collections.Dictionary result = spaceState.IntersectRay(query);

		IInteractable newInteractable = null;

		if (result.Count > 0)
		{
			GodotObject collider = result["collider"].As<GodotObject>();

			// Check if collider or its parent implements IInteractable
			if (collider is IInteractable interactable)
			{
				newInteractable = interactable;
			}
			else if (collider is Node node && node.GetParent() is IInteractable parentInteractable)
			{
				newInteractable = parentInteractable;
			}
		}

		// Update current interactable and HUD
		if (newInteractable != _currentInteractable)
		{
			_currentInteractable = newInteractable;

			if (_currentInteractable != null && _currentInteractable.CanInteract(this))
			{
				_hud?.ShowInteractionPrompt(_currentInteractable.GetInteractionPrompt());
			}
			else
			{
				_hud?.HideInteractionPrompt();
			}
		}
	}
}
