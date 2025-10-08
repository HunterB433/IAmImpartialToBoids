using Godot;
using System.Threading.Tasks;

// Used to control  the whole game logic / spawning the boid flock

public partial class Flock : Node2D
{
	[Export] public PackedScene BoidScene;

	[Export] public int StartingBoids = 5;       
	[Export] public int BoidsPerSpawn = 2;        
	[Export] public int MaxBoids = 100;        

	[Export] public float StartDelay = 10f;       
	[Export] public float DecreasePerSpawn = 0.9f; 
	[Export] public float MinDelay = 3f;       

	private int _spawned = 0;
	private bool _spawning = false;

	public override void _Ready()
	{
		// Spawn initial Boids
		for (int i = 0; i < StartingBoids; i++)
		{
			SpawnBoid();
			_spawned++;
		}

		// Starts a loop which spawns boids
		_spawning = true;
		_ = SpawnLoop();
	}

	// Spawns a boid every X seconds, where the time X gets quicker and quicker
	private async Task SpawnLoop()
	{
		float delay = StartDelay;

		// Makes sure its time to spawn a boid and we do not have more than the max
		while (_spawning && _spawned < MaxBoids)
		{
			for (int i = 0; i < BoidsPerSpawn && _spawned < MaxBoids; i++)
			{
				SpawnBoid();
				_spawned++;
			}
			await ToSignal(GetTree().CreateTimer(delay), "timeout");
			delay = Mathf.Max(MinDelay, delay - DecreasePerSpawn);
		}
	}

	// Instantiates a boid, and addes it to the tree
	private void SpawnBoid()
	{
		Boid boid = BoidScene.Instantiate<Boid>();
		var target = GetNodeOrNull<RigidBody2D>("Target");
		if (target != null)
			boid.SetTarget(target);
		AddChild(boid);
	}
}
