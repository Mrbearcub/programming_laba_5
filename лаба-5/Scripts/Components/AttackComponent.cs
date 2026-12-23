using Godot;
using System;

[GlobalClass]
public partial class AttackComponent : Node
{
    [Export]
	public float Damage { get; set; } = 10f;
    [Export]
	public float Cooldown { get; set; } = 1f;

    private double _timer;

    public override void _PhysicsProcess(double delta)
    {
        if (_timer > 0)
            _timer -= delta;
    }

    public void Attack(HealthComponent target)
	{
		if (target == null)
		{
			GD.Print("HealthComponent игрока не найден!");
			return;
		}

		if (_timer > 0)
			return;

		target.TakeDamage(Damage);

		GD.Print($"Атака! HP игрока: {target.CurrentHealth}");

		_timer = Cooldown;
	}
}