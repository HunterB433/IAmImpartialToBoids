using Godot;
using System.Collections.Generic;

// This section draws the forces on each BOID
// Its finicy and doesnt show the exact forces (Directions can get messed up for Target/Alignement)
// , but helps know when the forces are active

// If you wanna turn it on, flip the bool in Boid script

public partial class DebugCanvas : Node2D
{
	public List<(Vector2 start, Vector2 end, Color color)> debugLines = new();

	public override void _Draw()
	{
		foreach (var line in debugLines)
			DrawLine(line.start, line.end, line.color, 2f);

		// Draw small circle at center of the vectors (on the boid)
		foreach (var line in debugLines)
			DrawCircle(line.start, 3, Colors.White);
	}

	public void Refresh() => QueueRedraw();
}
