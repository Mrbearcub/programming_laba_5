using Godot;
using System;

public partial class RecoveryState : EnemyState
{
    [Export] public State Patrol { get; set; }
    [Export] public State Chase { get; set; }
    [Export] public State Attack { get; set; }

    [Export] public float HealPerSecond { get; set; } = 25f;
    [Export] public float RecoveryThreshold { get; set; } = 0.8f;

    public override void Enter()
    {
        Enemy.SetVisualState("Recovery", Colors.Green);
        Enemy.Movement.Stop();
    }

    public override void Process(double delta)
    {
        Enemy.Health.Heal(HealPerSecond * (float)delta);

        if (Enemy.Health.HealthRatio < RecoveryThreshold)
            return;

        if (Enemy.Detection.CanAttack())
        {
            Machine.ChangeState(Attack);
        }
        else if (Enemy.Detection.CanDetect())
        {
            Machine.ChangeState(Chase);
        }
        else
        {
            Machine.ChangeState(Patrol);
        }
    }

    public override void Exit()
    {
        Enemy.Movement.Stop();
    }
}