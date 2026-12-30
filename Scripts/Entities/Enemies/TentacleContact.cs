using Godot;
using System;

public partial class TentacleContact : EnemyMeleeContact
{
    [Export] public Tentacle tentacle;
    [Export] Node3D trackingPoint;

	public override void _PhysicsProcess(double delta)
	{
        GlobalPosition = trackingPoint.GlobalPosition;
        GlobalRotation = trackingPoint.GlobalRotation;
	}

    public override void OnWeaponHit(Node3D body)
    {
        if (tentacle.CanAttack())
        {
            base.OnWeaponHit(body);
            tentacle.Retract();
        }
    }
}
