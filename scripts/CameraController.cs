using Godot;
using System;

namespace scripts;

public partial class CameraController : Node3D
{
  [Godot.Export]
  public float MouseSensitivity = 0.002f;
  [Godot.Export]
  public float PitchLimit = 1.4f; // ~80 degres
  private float _pitch = 0f;
  private bool MouseInWindow = false;

  // Called when the node enters the scene tree for the first time.
  public override void _Ready()
  {
	Godot.Input.MouseMode = Input.MouseModeEnum.Captured;
  }

  public override void _Input(Godot.InputEvent @event)
  {
	if (@event is Godot.InputEventMouseMotion mouseMotion && this.MouseInWindow)
	{
	  // Horizontal
	  GetParent<Node3D>().RotateY(-mouseMotion.Relative.X * this.MouseSensitivity);

	  // Vertical - Gira só a camera
	  this._pitch -= mouseMotion.Relative.Y * this.MouseSensitivity;
	  this._pitch = Mathf.Clamp(this._pitch, -this.PitchLimit, this.PitchLimit);
	  this.Rotation = new Godot.Vector3(this._pitch, 0f, 0f);
	}

	// ESC para liberar o mouse
	if (@event.IsActionPressed("ui_cancel"))
	{
	  this.MouseInWindow = false;
	  Godot.Input.MouseMode = Input.MouseModeEnum.Visible;
	}

	// para recapturar o mouse
	if (@event is Godot.InputEventMouseButton mouseButton && mouseButton.Pressed)
	{
	  this.MouseInWindow = true;
	  Godot.Input.MouseMode = Godot.Input.MouseModeEnum.Captured;
	}
  }

  // Called every frame. 'delta' is the elapsed time since the previous frame.
  public override void _Process(double delta)
  {
  }
}
