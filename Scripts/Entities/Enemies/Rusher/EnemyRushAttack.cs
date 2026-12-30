using Godot;
using System;

public partial class EnemyRushAttack : IHE_Attack
{

	[Export] float forwardSpeed = 5;
	[Export] float speedMod = 1;
	[Export] float maxTurnPerSec = .1f;
	[Export] Area3D wallCollider;
	[Export] EnemyState smashHeadIntoWallState;
	[Export] float camRumbleOnSmash = .5f;


	public override EnemyState PhysicsProcess(double delta)
	{

		float desiredAngle = enem.meshRoot.Basis.Z.SignedAngleTo((GameMaster.Instance.GetPlayer().GlobalPosition.ReplaceY(0) - enem.meshRoot.GlobalPosition.ReplaceY(0)).Normalized(), Vector3.Up);
		float clampedAngle = Mathf.Clamp(desiredAngle, -(float)delta * maxTurnPerSec * Mathf.Pi, (float)delta * maxTurnPerSec * Mathf.Pi);
		enem.meshRoot.RotateY(clampedAngle);
		enem.cb.Velocity = enem.meshRoot.Basis.Z * forwardSpeed * speedMod;
		enem.cb.MoveAndSlide();
		enem.anim.Set(animMeta, Mathf.Clamp(enem.cb.Velocity.Length() / forwardSpeed, 0, 1));
		return null;
	}

	public override EnemyState Process(double delta)
	{

		if (wallCollider.GetOverlappingBodies().Count > 0)
		{
			((CameraController)GameMaster.Instance.mainCamRef).AddCameraRumble(camRumbleOnSmash);
			return smashHeadIntoWallState;
		}
		return null;
	}


}
