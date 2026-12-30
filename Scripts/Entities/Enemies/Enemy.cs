using Godot;
using System;
using System.Linq;

public partial class Enemy : Entity
{
	[Export] public bool debugStates = false;
	[Export] public NavigationAgent3D nav;
	[Export] public CharacterBody3D cb;
	[Export] public Node3D meshRoot;
	[Export] public AnimationTree anim;
	[Export] EnemyState startingState;
	[Export] Area3D detectionSphere;
	[Export] protected MeshInstance3D meshInstance;
	[Export] Mesh headlessMesh;
    [Export] protected PackedScene bloodSplat;
    [Export] protected PackedScene bloodSplatSmall;
	[Export] Godot.Collections.Array<AudioStream> sfx;
	[Export] AudioStream agroSFX;
	[Export] AudioStream painSFX;
	[Export] Godot.Collections.Array<IHE_Recoil> recoilStates;


	[Export] protected Node3D bloodPoint;
	[Export] public Node3D trackingPoint;
	[Export] public bool agrod = false;
    protected EnemyState currentState;
	// Called when the node enters the scene tree for the first time
	// 

	public virtual void SwitchState(EnemyState state)
	{
		if (state == null)
			return;

		if (currentState != null)
		{
			currentState.Exit();
		}
		state.Enter(this);

		if(debugStates)
		GD.Print($"{Name} current state: {state.Name}");

		currentState = state;
	}
	public override void _Ready()
	{
		SwitchState(startingState);
		base._Ready();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		FindDetectedObjects();
		SwitchState(currentState.Process(delta));
	}

	public override void _PhysicsProcess(double delta)
	{
		SwitchState(currentState.PhysicsProcess(delta));
	}

	public void FindDetectedObjects()
	{
		if (agrod)
			return;
		if (detectionSphere.HasOverlappingBodies())
		{
			agrod = true;
			if (agroSFX != null)
				SoundManager.Instance.RequesetSFXSoundAtLocation(agroSFX, GlobalPosition);
			SwitchState(currentState.DetectPlayerEvent());
		}

	}

	public virtual void HitEnemyFromDirection(float damage, float postureDamage, SwingDirection dir,float recoilForce)
	{
		TakeDamage(damage);
		TakePostureDamage(postureDamage);
		foreach (IHE_Recoil rec in recoilStates)
		{
			rec.SetRecoilForce(GameMaster.Instance.GetPlayer().GlobalPosition.DirectionTo(GlobalPosition).ReplaceY(0).Normalized(), recoilForce);
		}

		var inst = bloodSplatSmall.Instantiate();
        cb.AddSibling(inst);
        ((Node3D)inst).GlobalPosition = bloodPoint.GlobalPosition;
		if (alive && painSFX != null)
			SoundManager.Instance.RequesetSFXSoundAtLocation(painSFX, GlobalPosition);
		var state = currentState.HitEvent();
        if (state != null)
		{
			SwitchState(state);
		}
	}

	public override void Die()
	{
		base.Die();
        var inst = bloodSplat.Instantiate();
        cb.AddSibling(inst);
        ((Node3D)inst).GlobalPosition = bloodPoint.GlobalPosition;
		ChangeHeadmesh();
    }

	private async void ChangeHeadmesh()
	{
		await ToSignal(GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout);
		meshInstance.Mesh = headlessMesh;

	}

	public void PlaySound(int soundIndex)
	{
		SoundManager.Instance.RequesetSFXSoundAtLocation(sfx[soundIndex], GlobalPosition);
	}


}
