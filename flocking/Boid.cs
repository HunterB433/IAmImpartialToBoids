using Godot;
using System.Collections.Generic;

public partial class Boid : CharacterBody2D
{
	[Export] public float MaxSpeed = 250f; // Set to be very close to the target speed
	[Export] public float MaxForce = 120f;

	// Mess with these forces if you wanna see Boids be wierd!
	[Export] public float SeparationWeight = 3f;
	[Export] public float AlignmentWeight = 1.5f;
	[Export] public float CohesionWeight = .5f;
	[Export] public float FollowWeight = 4f;
	[Export] public float Randomness = 1.5f;

	[Export] public float NeighborRadius = 150f;
	[Export] public float FollowRadius = 30f;


	// FLIP ME if you wanna see Vectors forces visualized
	[Export] public bool ShowDebugLines = false;

	private List<Boid> _neighbors = new();
	private RigidBody2D _target;
	// Used for visualizing the vextors 
	private List<(Vector2 start, Vector2 end, Color color)> debugLines = new();
	

	public override void _Ready()
	{
		AddToGroup("Boids");
		var viewport = GetViewportRect();
		Position = new Vector2(GD.Randf() * viewport.Size.X, GD.Randf() * viewport.Size.Y);

		float angle = GD.Randf() * Mathf.Pi * 2;
		Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * MaxSpeed;

		LookAt(Position + Velocity);
	}

	// All boids target you
	public void SetTarget(RigidBody2D target) => _target = target;

	public override void _PhysicsProcess(double delta)
	{
		UpdateNeighbors();
		debugLines.Clear();
		
		// Apply all forces
		Vector2 separationForce = Separation() * SeparationWeight;
		Vector2 alignmentForce  = Alignment()  * AlignmentWeight;
		Vector2 cohesionForce   = Cohesion()   * CohesionWeight;
		Vector2 followForce     = Centralization() * FollowWeight;
		Vector2 randomForce     = Wander() * Randomness;

		Vector2 acceleration = separationForce + alignmentForce + cohesionForce + followForce + randomForce;
		Velocity += acceleration * (float)delta;
		Velocity = Velocity.LimitLength(MaxSpeed);

		MoveAndSlide();
		LookAt(Position + Velocity);
		HandleScreenWrap();
		QueueRedraw();
	}

	// They steer towards you while accounting for thier other velocities
	private Vector2 SteerTowards(Vector2 desired)
	{
		Vector2 steer = desired - Velocity;
		return steer.LimitLength(MaxForce);
	}

	private void UpdateNeighbors()
	{
		_neighbors.Clear();
		foreach (var boid in GetTree().GetNodesInGroup("Boids"))
		{
			if (boid == this) continue;
			var other = (Boid)boid;
			if (Position.DistanceTo(other.Position) <= NeighborRadius)
				_neighbors.Add(other);
		}
	}

	// Pushes Boids away from thier neighbors
	// Closer the Boids, stronger the force
	private Vector2 Separation()
	{
		if (_neighbors.Count == 0) return Vector2.Zero;

		Vector2 sum = Vector2.Zero;
		foreach (var n in _neighbors)
		{
			Vector2 off = Position - n.Position;
			float d = off.Length();
			if (d > 0) sum += off / (d * d);
			if (ShowDebugLines) debugLines.Add((Vector2.Zero, n.Position - Position, Colors.Red));
		}

		if (sum == Vector2.Zero) return Vector2.Zero;
		Vector2 desired = sum.Normalized() * MaxSpeed;
		Vector2 force = SteerTowards(desired);

		if (ShowDebugLines) debugLines.Add((Vector2.Zero, force * 0.4f, Colors.DarkRed));
		return force;
	}

	// Adds a force vector of the AVG of all
	// neighboring boid velocities
	private Vector2 Alignment()
	{
		if (_neighbors.Count == 0) return Vector2.Zero;

		Vector2 avgVel = Vector2.Zero;
		foreach (var n in _neighbors)
			avgVel += n.Velocity;

		avgVel /= _neighbors.Count;
		if (avgVel == Vector2.Zero) return Vector2.Zero;

		Vector2 desired = avgVel.Normalized() * MaxSpeed;
		Vector2 force = SteerTowards(desired);

		if (ShowDebugLines) debugLines.Add((Vector2.Zero, force * 0.4f, Colors.Blue));
		return force;
	}

	// Calculates a force that pulls the boid toward the center
	// of the local boid neighboorhood
	// This point is the AVG center of all boids 
	private Vector2 Cohesion()
	{
		if (_neighbors.Count == 0) return Vector2.Zero;

		Vector2 com = Vector2.Zero;
		foreach (var n in _neighbors)
			com += n.Position;
		com /= _neighbors.Count;

		Vector2 toCenter = com - Position;
		if (toCenter == Vector2.Zero) return Vector2.Zero;

		float strength = Mathf.Clamp(toCenter.Length() / NeighborRadius, 0f, 1f);
		Vector2 desired = toCenter.Normalized() * MaxSpeed * strength;
		Vector2 force = SteerTowards(desired);

		if (ShowDebugLines) debugLines.Add((Vector2.Zero, force * 0.4f, Colors.Yellow));
		return force;
	}

	// Pulls the boid towards the Target
	private Vector2 Centralization()
	{
		if (_target == null) return Vector2.Zero;

		Vector2 toTarget = _target.GlobalPosition - GlobalPosition;
		float dist = toTarget.Length();

		if (ShowDebugLines && dist > 0.1f)
			debugLines.Add((Vector2.Zero, toTarget.Normalized() * 50f, Colors.Orange));

		if (dist < FollowRadius) return Vector2.Zero;

		Vector2 desired = toTarget.Normalized() * MaxSpeed;
		Vector2 force = SteerTowards(desired);

		if (ShowDebugLines) debugLines.Add((Vector2.Zero, force * 0.4f, Colors.DarkOrange));
		return force;
	}

	// Small random montion, makes Boids more lifelike
	private Vector2 Wander()
	{
		Vector2 jitterDir = new Vector2(
			(float)GD.RandRange(-1, 1),
			(float)GD.RandRange(-1, 1)
		).Normalized();

		return jitterDir * (MaxForce * 0.25f);
	}

	private void HandleScreenWrap()
	{
		Vector2 size = GetViewportRect().Size;
		Vector2 pos = Position;

		if (pos.X < 0) pos.X += size.X;
		if (pos.X > size.X) pos.X -= size.X;
		if (pos.Y < 0) pos.Y += size.Y;
		if (pos.Y > size.Y) pos.Y -= size.Y;

		Position = pos;
	}

	public override void _Draw()
	{
		if (!ShowDebugLines) return;

		foreach (var line in debugLines)
			DrawLine(line.start, line.end, line.color, 2f);

		DrawCircle(Vector2.Zero, 3, Colors.White);
	}
}
