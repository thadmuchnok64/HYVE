using Godot;
using System;

public partial class HitWallHeadRecoil : EnemyState
{
	[Export] protected float recoilTime = .3f;
	[Export] protected EnemyState hitRecoilState;

	[Export] protected EnemyState movingState;
    [Export] protected EnemyState deadState;
	[Export] Curve recoilOverTime;

	Vector3 recoilDirection = Vector3.Zero;
	float recoilMaxSpeed;
	bool stunOver = false;

    protected float timer = 0;

	public override EnemyState Enter(Enemy enemy)
	{
		base.Enter(enemy);
		stunOver = false;
		timer = 0;
		if(enem.nav != null)
		enem.nav.TargetPosition = GameMaster.Instance.GetPlayer().Position;
		enem.anim.Set($"parameters/{animMetaState}/{animMeta}/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
		StunAnim();
		return null;
	}

	private async void StunAnim()
	{
	//	await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
	//	enem.anim.ProcessMode = ProcessModeEnum.Disabled;
	//	await ToSignal(GetTree().CreateTimer(StaticHelpers.animationStunTime), SceneTreeTimer.SignalName.Timeout);
	//	enem.anim.ProcessMode = ProcessModeEnum.Inherit;
		stunOver = true;

	}
	public override EnemyState Process(double delta)
	{
		if (!stunOver)
			return null;
		timer += (float)delta;
		if (timer>recoilTime)
		{
			if(enem.alive)
				return movingState;
			else
				return deadState;
		}
		return null;
	}

	public override EnemyState PhysicsProcess(double delta)
	{
		if (!stunOver)
			return null;
		enem.cb.Velocity = recoilDirection * recoilMaxSpeed * recoilOverTime.Sample((timer / recoilTime).Clamp01());
		enem.cb.MoveAndSlide();

		return base.PhysicsProcess(delta);
	}
	public override EnemyState HitEvent()
	{
		if (!enem.alive)
			return deadState;
		return hitRecoilState;

	}

	public void SetRecoilForce(Vector3 dir, float force)
	{
		recoilDirection = dir;
		recoilMaxSpeed = force;
	}
}
