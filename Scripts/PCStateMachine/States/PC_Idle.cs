using Godot;
using System;

public partial class PC_Idle : PCState
{

	[Export] PCState walkState;
	[Export] PCState attackState;
	[Export] PCState attackLowState;
	[Export] PCState recoilState;
	[Export] PCState blockState;
	[Export] PCState interactState;
	[Export] PCState trackingState;
	[Export] PCState inventoryState;
	[Export] PCState fallingState;


    [Export] float attackStaminaCost = 25f;

	[Export] float dragForce;

	bool crouching = false;
	// Called when the node enters the scene tree for the first time.
	public override PCState ManageInput(InputEvent @event)
	{
        if (@event.IsActionPressed("Interact"))
        {
			if (stateMachine.CanInteract())
				return interactState;
        }
        if (@event.IsActionPressed("Attack"))
		{
			if (!stateMachine.ConsumeStamina(attackStaminaCost))
				return null;
			if (crouching)
				return attackLowState;
			else
				return attackState;
		}
		if (@event.IsActionPressed("Block"))
		{
			return blockState;
		}
		if (@event.IsActionPressed("LockOn"))
		{
			if (stateMachine.AttemptTracking() != null)
			{
				return trackingState;
			}
        }
        if (@event.IsActionPressed("Inventory"))
        {
			bool open = stateMachine.TriggerInventory();
			if (open)
				return inventoryState;
        }
        return null;
	}
	public override PCState PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		/*
		if (cb.Velocity.Y < 0.2f && !cb.IsOnFloor())
		{
			return fallState;
		}
		*/
		//movement
		if (!cb.IsOnFloor())
		{
			return fallingState;
		}
		Vector2 movement = new Vector2(Input.GetAxis("MoveLeft", "MoveRight"), Input.GetAxis("MoveUp", "MoveDown"));
		if (movement.Length() > .1f)
		{
			return walkState;
		}
		else
		{
			_SlowGroundMovement(delta);
		}
		//Gravity
		//_ApplyGravity(delta);

		cb.MoveAndSlide();


		var hVel = new Vector3(cb.Velocity.X, 0, cb.Velocity.Z);
		if (hVel.Length() > .2f)
		{
			//cb.LookAt(cb.Position - hVel.Normalized() * 5, Vector3.Up);
			//cb.Rotation = new Vector3(0, cb.Rotation.Y, 0);
		}
		if (cb.IsOnFloor())
		{
			//if (Input.GetActionStrength("Sprint") > .1)
			//{
				//return sprintState;
			//}

		}

		return null;

	}


	private void _SlowGroundMovement(double delta)
	{
		var newLen = (cb.Velocity.Length() - dragForce * (float)delta);
		if (newLen <= 0)
		{
			cb.Velocity = new Vector3(0, cb.Velocity.Y, 0);
			return;
		}
		cb.Velocity = cb.Velocity.Normalized() * newLen;
	}

	public override PCState Process(double delta)
	{
		crouching = Input.IsActionPressed("Crouch");
		if (crouching)
		{
			anim.Set($"parameters/{animMetaState}/Transition/transition_request", "crouch");
		}
		else
		{
			anim.Set($"parameters/{animMetaState}/Transition/transition_request", "stand");
			if (stateMachine.health > stateMachine.maxHealth / 2f || stateMachine.tracking)
			{
				anim.Set($"parameters/{animMetaState}/Hurt/transition_request", "Fine");
			}
			else
			{
				anim.Set($"parameters/{animMetaState}/Hurt/transition_request", "Hurt");

			}

		}
		return base.Process(delta);
	}
	

	public override PCState HitByEnemyEvent()
	{
		return recoilState;
	}
}
