using Godot;
using System;

public partial class Target : RigidBody2D
{
	[Export] public float moveSpeed = 265f;  // Made to be just barely faster than the boids
	[Export] public float maxX = 1600f;
	[Export] public float maxY = 900f;
	[Export] public float minX = 0f;
	[Export] public float minY = 0f;

	private bool _stopped = false;

	// Signal for when target is touched
	[Signal] public delegate void TargetTouchedEventHandler();

	public override void _PhysicsProcess(double delta)
	{
		if (_stopped)
			return;

		Vector2 direction = Vector2.Zero;
		if (Input.IsActionPressed("move_right"))
			direction.X += 1;
		if (Input.IsActionPressed("move_left"))
			direction.X -= 1;
		if (Input.IsActionPressed("move_down"))
			direction.Y += 1;
		if (Input.IsActionPressed("move_up"))
			direction.Y -= 1;

		if (direction != Vector2.Zero)
			direction = direction.Normalized();

		Vector2 oldPos = Position;
		Position += direction * moveSpeed * (float)delta;

		// Clamp
		Position = new Vector2(
			Mathf.Clamp(Position.X, minX, maxX),
			Mathf.Clamp(Position.Y, minY, maxY)
		);
		
	}

	public void StopMovement()
	{
		_stopped = true;
	}

	// Detect collision with Boid
	private void _on_body_entered(Node body)
	{
		if (body is Boid && !_stopped)
		{
			GD.Print("Target touched by Boid!");
			EmitSignal(SignalName.TargetTouched);
			
			// Stops movement, and this funct being called again
			StopMovement();
		}
	}
}
