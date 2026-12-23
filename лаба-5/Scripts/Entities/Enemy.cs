using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
    [Export] public HealthComponent Health { get; set; }
    [Export] public MoveComponent Movement { get; set; }
    [Export] public DetectionComponent Detection { get; set; }
    [Export] public AttackComponent Combat { get; set; }

    [Export] public Sprite2D Sprite { get; set; }
    [Export] public Label StateLabel { get; set; }
    [Export] public ProgressBar HealthBar { get; set; }


	public override void _Ready()
	{
		Health.Died += Die;
	}


    public override void _Process(double delta)
    {
        HealthBar.MaxValue = Health.MaxHealth;
        HealthBar.Value = Health.CurrentHealth;
    }

    public void SetVisualState(string stateName, Color color)
    {
        StateLabel.Text = stateName;
        Sprite.Modulate = color;
    }

	private void Die()
	{
		Movement.Stop();

		QueueFree();
	}
}