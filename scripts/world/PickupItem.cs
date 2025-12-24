using Godot;

public partial class PickupItem : StaticBody3D, IInteractable
{
	[Export] public string ItemName = "Test Item";

	public void Interact(Player player)
	{
		GD.Print($"Player picked up: {ItemName}");
		QueueFree(); // Remove from scene
	}

	public string GetInteractionPrompt()
	{
		return $"[E] Pick up {ItemName}";
	}

	public bool CanInteract(Player player)
	{
		return true;
	}
}
