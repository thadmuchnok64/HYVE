using Godot;
using System;

public partial class ToolShelf : InteractableObject
{
	// Called when the node enters the scene tree for the first time.
	public override void TriggerGizmo(PCStateMachine pc)
	{
		interactSuccess = false;
		HUDManager.instance.QueueDialogue(defaultMessage);

	}
}
