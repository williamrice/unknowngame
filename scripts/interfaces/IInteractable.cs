using Godot;

public interface IInteractable
{
	void Interact(Player player);
	string GetInteractionPrompt();
	bool CanInteract(Player player);
}
