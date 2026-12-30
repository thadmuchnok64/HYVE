using Godot;
using System;

public partial class CameraController : Camera3D
{

	[Export] Node3D currentTrackingObject;
	[Export] Curve switchPositionCurve;
	[Export] float timeToSwitchPos = .3f;
	[Export] Curve cameraCurve;
	[Export] Node3D mouseRay;
	[Export] float typicalFOV = 30;
	[Export] float trackingFOV = 25f;
	MouseInteractable selectedMouseObject = null;
	float timer = 5;
	Vector3 prevPosition = Vector3.Zero;
	Quaternion prevRot;

	bool mouseInteracting = false;
	float targetFOV = 30f;
	float oldFOV;
	float fovTimer = 0;
	
	[Export] float timeToShiftFov = .3f;
	[Export] float rumbleDecayFactorPerSec = 4f;

	float currentCameraRumbleEnergy = 0;
	public void SetTrackingObject(Node3D newObj) // might change this later to use camera states instead.
	{
		prevPosition = GlobalPosition;
		prevRot = GlobalBasis.GetRotationQuaternion();
		currentTrackingObject = newObj;
		timer = 0;
	}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		targetFOV = typicalFOV;
	}

	public void AddCameraRumble(float intensity)
	{
		currentCameraRumbleEnergy += intensity;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	/*
	public override void _Process(double delta)
	{
		timer += (float)delta;
		var val = switchPositionCurve.Sample(Math.Clamp(timer / timeToSwitchPos, 0, 1));

        GlobalPosition = prevPosition.Lerp(currentTrackingObject.GlobalPosition, val);
		GlobalRotation = prevRot.Slerp(currentTrackingObject.GlobalBasis.GetRotationQuaternion(),cameraCurve.Sample(val)).GetEuler();
		//Quaternion = prevRot.Slerp(currentTrackingObject.Basis.GetRotationQuaternion(), val);
		mouseRay.GlobalPosition = ProjectPosition(GetViewport().GetMousePosition(),.1f);
		mouseRay.LookAt(ProjectPosition(GetViewport().GetMousePosition(), 1f));
		MouseUpdate();
		UpdateFov(delta);
		base._Process(delta);
    }
	*/
	public override void _PhysicsProcess(double delta)
	{
		timer += (float)delta;
		var val = switchPositionCurve.Sample(Math.Clamp(timer / timeToSwitchPos, 0, 1));

		GlobalPosition = prevPosition.Lerp(currentTrackingObject.GlobalPosition, val) + StaticHelpers.RandomVector()*currentCameraRumbleEnergy;
		GlobalRotation = prevRot.Slerp(currentTrackingObject.GlobalBasis.GetRotationQuaternion(), cameraCurve.Sample(val)).GetEuler();
		//Quaternion = prevRot.Slerp(currentTrackingObject.Basis.GetRotationQuaternion(), val);
		mouseRay.GlobalPosition = ProjectPosition(GetViewport().GetMousePosition(), .1f);
		mouseRay.LookAt(ProjectPosition(GetViewport().GetMousePosition(), 1f));
		MouseUpdate();
		UpdateFov(delta);
		base._PhysicsProcess(delta);
	}

	public override void _Process(double delta)
	{

		currentCameraRumbleEnergy = (currentCameraRumbleEnergy - (float)delta* rumbleDecayFactorPerSec).Floor0();
	}

	private void MouseUpdate()
	{
		if (mouseInteracting)
		{
			var col = ((RayCast3D)mouseRay.GetChild(0)).GetCollider();
			if (col != null && col is MouseInteractable)
			{
				if (selectedMouseObject == null || selectedMouseObject != col)
				{
						if (selectedMouseObject != null)
							selectedMouseObject.MouseOff();
					selectedMouseObject = ((MouseInteractable)col);
					selectedMouseObject.MouseOn();
				}
			}
			else
			{
				if (selectedMouseObject != null)
				{
					selectedMouseObject.MouseOff();
					selectedMouseObject = null;
				}
			}
		}
	}
	public void TriggerMouseInteraction(bool interacting)
	{
		mouseInteracting = interacting;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton)
		{
			if (((InputEventMouseButton)@event).ButtonIndex == MouseButton.Left && @event.IsReleased())
			{
				MousePress();
			}
		}
	}

	private void UpdateFov(double delta)
	{
		fovTimer += (float)delta;
		Fov = Mathf.Lerp(oldFOV, targetFOV, (fovTimer / timeToShiftFov).Clamp01());
	}

	public void TrackingFOV()
	{
		fovTimer = 0;
		oldFOV = Fov;
		targetFOV = trackingFOV;
	}

	public void ResetFOV()
	{
		fovTimer = 0;
		oldFOV = Fov;
		targetFOV = typicalFOV;
	}

	private void MousePress()
	{
		if (selectedMouseObject != null)
			selectedMouseObject.MousePress();
	}
}
