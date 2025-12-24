using Godot;

public partial class Hud : Control
{
	private ProgressBar _healthBar;
	private ProgressBar _staminaBar;
	private Label _debugLabel;
	private Label _promptLabel;
	private Player _player;


	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Ignore;

		_healthBar = GetNode<ProgressBar>("PlayerStats/VBoxContainer/HealthBar");
		_staminaBar = GetNode<ProgressBar>("PlayerStats/VBoxContainer/StaminaBar");
		_debugLabel = GetNode<Label>("PlayerStats/VBoxContainer/DebugLabel");
		_promptLabel = GetNode<Label>("InteractionPrompt/PromptLabel");

	}

	public override void _Process(double delta)
	{
		// Update HUD every frame if we have a player reference
		if (_player != null && IsInstanceValid(_player))
		{
			UpdatePlayerPosition(_player.GlobalPosition);
			// Later: UpdateHealth(_player.CurrentHealth, _player.MaxHealth);
		}
	}

	public void SetPlayer(Player player)
	{
		_player = player;

		if (_player != null)
		{
			GD.Print($"HUD now tracking player: {_player.Name}");
		}
	}

	public void ShowInteractionPrompt(string prompt)
	{
		if (_promptLabel != null)
		{
			_promptLabel.Text = prompt;
			_promptLabel.Visible = true;
		}
	}

	public void HideInteractionPrompt()
	{
		if (_promptLabel != null)
		{
			_promptLabel.Visible = false;
		}
	}

	public void UpdateHealth(float current, float max)
	{
		if (_healthBar != null)
		{
			_healthBar.MaxValue = max;
			_healthBar.Value = current;
		}
	}

	public void UpdateStamina(float current, float max)
	{
		if (_staminaBar != null)
		{
			_staminaBar.MaxValue = max;
			_staminaBar.Value = current;
		}
	}

	private void UpdatePlayerPosition(Vector3 position)
	{
		if (_debugLabel != null)
		{
			int fps = (int)Engine.GetFramesPerSecond();
			_debugLabel.Text = $"FPS: {fps} | Pos: ({position.X:F1}, {position.Y:F1}, {position.Z:F1})";
		}
	}
}
