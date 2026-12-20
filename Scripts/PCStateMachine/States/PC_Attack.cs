using Godot;
using System;

public partial class PC_Attack : PCState
{

	[Export] PCState walkState;
	[Export] PCState idleState;
	[Export] PCState attackFollowup;
	[Export] PCState recoilState;
	[Export] PCState blockState;

	[Export] float followUpMinTime = -1; // -1 = cant followup
	[Export] float followUpMaxTime = -1;
	[Export] float tempLength = .8f;
	[Export] public float attackStaminaCost = 25f;
	[Export] string animMeta2;
	[Export] AttackType attackType;
	[Export] bool canSteerDirection = true;

	bool crouching = false;
	float timer;

	[Export] float dragForce;
	// Called when the node enters the scene tree for the first time.
	public override PCState ManageInput(InputEvent @event)
	{
		if(followUpMinTime>-1 && timer >= followUpMinTime && timer <= followUpMaxTime)
		if (@event.IsActionPressed("Attack"))
		{
				if (attackFollowup == null || !stateMachine.ConsumeStamina(attackStaminaCost))
					return null;
				if (attackFollowup == this)
					Enter();
				else
				return attackFollowup;
		}
		return null;
	}

	public PC_Attack IsFollowupValid() // Returns followup if valid, otherwise returns itself
	{
		if (attackFollowup != null &&
			(followUpMinTime > -1 && timer >= followUpMinTime && timer <= followUpMaxTime))
		{
			return (PC_Attack)attackFollowup;
		}
		else
			return this;
	}
	public override PCState PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);

		Vector2 movement;
		if(!canSteerDirection)
		movement = new Vector2(0,1);
		else
		movement = new Vector2(Input.GetAxis("MoveRight", "MoveLeft"), Input.GetAxis("MoveDown", "MoveUp"));

		if (movement.Length() > .1f)
		{
			_Move(movement, delta);
		}
		else
		{
			_SlowGroundMovement(delta);
		}
        //Gravity
        //_ApplyGravity(delta);

        var hVel = new Vector3(cb.Velocity.X, 0, cb.Velocity.Z);
        if (stateMachine.tracking)
        {
            meshRoot.LookAt(stateMachine.trackingObject.GlobalPosition, Vector3.Up);
            meshRoot.Rotation = new Vector3(0, meshRoot.Rotation.Y + MathF.PI, 0);
            var vec = new Vector2(meshRoot.Basis.X.Dot(cb.Velocity), meshRoot.Basis.Z.Dot(cb.Velocity)).Normalized();
           // anim.Set(animWalkBlendMeta, vec);
        }
        else if (hVel.Length() > .2f)
        {
            //anim.Set(animWalkBlendMeta, new Vector2(0, 1));
            meshRoot.LookAt(cb.Position - hVel.Normalized() * 5, Vector3.Up);
            //meshRoot.Rotation = new Vector3(0, meshRoot.Rotation.Y, 0);
        }
      //  anim.Set(animMeta, Mathf.Clamp(hVel.Length() / animLerpMod, 0, 1));


        cb.MoveAndSlide();

        return null;

	}

	public override void _Process(double delta)
	{
		timer += (float)delta; // This timer is independent of the statemachine timer because 
	}

	public override PCState Process(double delta)
	{
		if (timer > tempLength)
		{
			if (Input.IsActionPressed("Block"))
			{
				return blockState;
			}
			return idleState;
		}
		return base.Process(delta);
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

	public override PCState Enter()
	{
		timer = 0;
		stateMachine.currentWeapon.SetCurrentHitbox(attackType);
		anim.Set($"parameters/{animMetaState}/Transition/transition_request", animMeta);
		if (animMeta2 != null)
		{
			anim.Set($"parameters/{animMetaState}/{animMeta2}/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
		}
		cb.Velocity = Vector3.Zero;
		return base.Enter();
	}

	public override PCState HitByEnemyEvent()
	{
		return recoilState;
	}

}
