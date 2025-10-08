using Godot;
using System;

public partial class GameUI : CanvasLayer
{
	// These get connected via Inspector
	[Export] public Label TimerLabel;
	[Export] public Target TargetRef;
	[Export] public Button RestartButton; 

	private float _elapsedTime = 0f;
	private bool _running = true;

	// These connect the signals 
	public override void _Ready()
	{
		if (TargetRef != null)
			TargetRef.TargetTouched += OnTargetTouched;
			
		if (RestartButton != null)
		{
			// Make sure restart button isnt showing
			RestartButton.Visible = false;
			RestartButton.Pressed += OnRestartPressed;
		}
	}

	// Increments timer, and updates text
	public override void _Process(double delta)
	{
		if (!_running)
			return;

		_elapsedTime += (float)delta;
		TimerLabel.Text = $"Time: {_elapsedTime:F2}";
	}

	// Stop timer when hit
	private void OnTargetTouched()
	{
		_running = false;
		
		// Show the restart button
		RestartButton.Visible = true;
		  
		 TimerLabel.Text += $"\nYou lasted {_elapsedTime:F2} seconds!";
	}
	
	private void OnRestartPressed()
	{
		GetTree().ReloadCurrentScene();
	}
}
