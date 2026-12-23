using Godot;
using System;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 200f;
    [Export] public float AttackRadius { get; set; } = 100f;

    [Export] public HealthComponent Health { get; set; }
    [Export] public AttackComponent Combat { get; set; }
    [Export] public ProgressBar HealthBar { get; set; }



	public override void _Ready()
	{
		Health.Died += Die;
	}


    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector(
            "move_left",
            "move_right",
            "move_up",
            "move_down"
        );

        Velocity = direction * Speed;
        MoveAndSlide();

        if (Input.IsActionJustPressed("attack"))
        {
            Attack();
        }
    }

    public override void _Process(double delta)
    {
        HealthBar.MaxValue = Health.MaxHealth;
        HealthBar.Value = Health.CurrentHealth;
    }

    private void Attack()
    {
        Enemy nearestEnemy = null;
        float minDistance = AttackRadius;

        foreach (Node node in GetTree().GetNodesInGroup("enemy"))
        {
            if (node is not Enemy enemy)
                continue;

            float distance = GlobalPosition.DistanceTo(
                enemy.GlobalPosition
            );

            if (distance <= minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null)
        {
            Combat.Attack(nearestEnemy.Health);
        }
    }

	

	private void Die()
	{
		Velocity = Vector2.Zero;

		SetPhysicsProcess(false);
	}


	public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("quit"))
        {
            GetTree().Quit();
        }
    }
}