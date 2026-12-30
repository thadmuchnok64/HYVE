using Godot;
using System;
using System.Collections.Generic;

public partial class HUDManager : Control
{
	[Export] public AnimationTree anim;
	[Export] AudioStreamPlayer2D aud;

	[Export] RichTextLabel dialogueBox;
	[Export] UIState currentState;

	bool inventoryOpen = false;


	[Export] TextureProgressBar staminaBar;
	[Export] TextureProgressBar healthBar;
	[Export] HSlider posBar;
	[Export] AudioStream inventoryInSFX, inventoryOutSFX;
	[Export] AudioStream navSFX;
	[Export] AudioStream uiConfirmSFX;
	[Export] EquipmentScreen equipmentScreen;
	[Export] DialogueState dialogueScreen;
	[Export] LoreMenu loreMenu;
	[Export] RichTextLabel interactText;
	[Export] AudioStream interactSFX;
	[Export] float shakeRate = 10;
	[Export] float shakeLevel = 4;
	[Export] AudioStream trackOnSFX, trackOffSFX;
	[Export] RichTextLabel itemCollectText;
	[Export] Panel playerInfo;


	[Export] float trackerOffset = 32;

	[Export] Control tracker;
	float playerInfoFadeTimer = 0;
	[Export] float timeToFadeOutPlayerInfo = 4f;

	Queue<string> pendingDialogues;
	bool dialoguePending = false;



	public static HUDManager instance;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (instance != null)
		{
			GD.Print("wtf");
		}
		else { instance = this; }
		pendingDialogues = new Queue<string>();
		AnimateOutDialogue();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	bool showingInfo = false;
	public override void _Process(double delta)
	{
		if (dialoguePending)
		{
			AnimateInDialogue();
		}
		playerInfoFadeTimer += (float)delta;
		if(playerInfoFadeTimer > timeToFadeOutPlayerInfo && showingInfo == true)
		{
			showingInfo = false;
			PlayerInfoOut();
		}
		else if (playerInfoFadeTimer < timeToFadeOutPlayerInfo && showingInfo == false)
		{
			showingInfo = true;
			PlayerInfoIn();
		}
	}
	public override void _PhysicsProcess(double delta)
	{
		playerInfo.Position = GetCurrentCam().UnprojectPosition(((PCStateMachine)GameMaster.Instance.GetPlayer().GetChild(0)).playerInfoPivot.GlobalPosition) - (playerInfo.Size / 2f);// - new Vector2(0, trackerOffset);

	}
	public Camera3D GetCurrentCam()
	{
		return GetViewport().GetCamera3D();
	}

	public void QueueDialogue(string msg)
	{
		pendingDialogues.Enqueue(msg);
		dialoguePending = true;
	}

	private void AnimateInDialogue()
	{
		if (pendingDialogues.Count <= 0)
			return;
		dialogueBox.Text = pendingDialogues.Dequeue();
		anim.Set("parameters/Main/Dialogue/transition_request", "in");
    }
    private void AnimateOutDialogue()
    {
        anim.Set("parameters/Main/Dialogue/transition_request", "out");
    }


	public void PlayerInfoIn()
	{
        anim.Set("parameters/Main/PlayerInfo/transition_request", "in");
    }

    public void PlayerInfoOut() { 
        anim.Set("parameters/Main/PlayerInfo/transition_request", "out");
    }

	public void ItemCollectIn(Collectable c)
	{
		anim.Set("parameters/Main/ItemCollect/transition_request", "in");
		itemCollectText.Text = $"{c.DisplayName.ToUpper()} FOUND!";
	}

	public void ItemCollectOut()
	{
		anim.Set("parameters/Main/ItemCollect/transition_request", "out");
	}
	public bool TryAdvanceDialogue() // returns false if the dialogue has reached the end of the queue
	{
		if (pendingDialogues.Count <= 0)
		{
			dialoguePending = false;
			AnimateOutDialogue();
			return false;
		}
        dialogueBox.Text = pendingDialogues.Dequeue();
        if (pendingDialogues.Count <= 0)
        {
            dialoguePending = false;
            AnimateOutDialogue();
            return false;
        }
		return true;
    }

	public void RequestDialogue(DA_DialogueTree tree,Node3D pivot,Node3D altSierraPivot = null)
	{
		dialogueScreen.loadedDialogue = tree;
		dialogueScreen.npcPivot = pivot;
		dialogueScreen.altPCPivot = altSierraPivot;
		SwitchState(dialogueScreen);

	}

	public bool IsDialogueOpen()
	{
		return currentState == dialogueScreen;
	}

	public void SnapTrackerToPoint(Vector3 globalPos,Camera3D cam)
	{
		tracker.Position = cam.UnprojectPosition(globalPos)-(tracker.Size/2f) - new Vector2(0,trackerOffset);
		playerInfoFadeTimer = 0f;
	}

	public void ShowTracker(bool showing)
	{
		if (showing)
		{
			anim.Set("parameters/Main/LockOn/transition_request", "in");
			aud.Stream = trackOnSFX;
			aud.Play();
		}
		else
		{
			anim.Set("parameters/Main/LockOn/transition_request", "out");
			aud.Stream = trackOffSFX;
			aud.Play();
		}
	}

	public bool ToggleInventory(InventoryManager inventoryToOpen)
	{
		inventoryOpen = !inventoryOpen;
		if (inventoryOpen)
		{
			aud.Stream = inventoryInSFX;
			aud.Play();
			equipmentScreen.RefreshInventory(inventoryToOpen);
			SwitchState(equipmentScreen);
		}
		else
		{
			aud.Stream = inventoryOutSFX;
			aud.Play();
            SwitchState(null);
        }
        return inventoryOpen;
	}

	public void ToggleLore(LoreNote note)
	{
		if(currentState == null)
		{
			SwitchState(loreMenu);
			loreMenu.Populate(note);
		}
		else
		{
			SwitchState(null);
		}
	}

	public void ProgressDialogueViaCutsceneBreak()
	{
		if (currentState != dialogueScreen)
		{
			SwitchState(dialogueScreen);
		}
		dialogueScreen.ProgressDialogue();
	}

	bool interactShowing = false;
	public void ToggleInteractText(bool show, string text = "")
	{
		if (interactShowing == show)
			return;
		interactText.Text = $"[shake rate={shakeRate} level={shakeLevel} connected=0]{text}[/shake]";
		if (show)
		{
			anim.Set("parameters/Main/Interact/transition_request", "in");
			aud.Stream = interactSFX;
			aud.Play();
		}
		else
			anim.Set("parameters/Main/Interact/transition_request", "out");
		interactShowing = show;
	}

	public void ToggleDialogueBranch(bool show)
	{
		if(show)
			anim.Set("parameters/Main/Branch/transition_request", "in");
		else
			anim.Set("parameters/Main/Branch/transition_request", "out");


	}
	public void PlaySound(AudioStream sample)
	{
		aud.Stream = sample;
		aud.Play();
	}

	public void NavigationSound()
	{
		aud.Stream = navSFX;
		aud.Play();
	}

	public void ConfirmSound()
	{
		aud.Stream = uiConfirmSFX;
		aud.Play();
	}

	#region Bars
	public void SetStamina(float current, float max)
	{
		staminaBar.MaxValue = max;
		staminaBar.Value = current;
		playerInfoFadeTimer = 0;
	}

	public void SetHealth(float current, float max)
	{
		healthBar.MaxValue = max;
		healthBar.Value = current;
		playerInfoFadeTimer = 0;

	}

	public void SetPosture(float current, float max)
	{
		posBar.MaxValue = max;
		posBar.Value = max-current;
		playerInfoFadeTimer = 0;

	}
	#endregion


	#region State Machine Functions
	public void SwitchState(UIState deltaState)
	{
		if (currentState != null)
			currentState.Exit();
		if(deltaState != null)
		{
			currentState = deltaState.Enter();
		} else { currentState = null; }
	}

    public override void _Input(InputEvent @event)
    {
		if (currentState == null)
			return;
        UIState state = currentState.ManageInput(@event);
        if (state != null)
            SwitchState(state);
    }
    #endregion
}
