using Godot;
using System;

public partial class ChaseState : EnemyState
{
    [Export] public State Patrol { get; set; }
    [Export] public State Attack { get; set; }
    [Export] public State Retreat { get; set; }

    [Export] public float RetreatThreshold { get; set; } = 0.25f;

    public override void Enter()
    {
        Enemy.SetVisualState("Chase", Colors.Orange);
    }

    public override void Process(double delta)
    {
        if (Enemy.Health.HealthRatio <= RetreatThreshold)
        {
            Machine.ChangeState(Retreat);
            return;
        }

        if (!Enemy.Detection.CanDetect())
        {
            Machine.ChangeState(Patrol);
            return;
        }

        if (Enemy.Detection.CanAttack())
        {
            Machine.ChangeState(Attack);
            return;
        }

        Enemy.Movement.MoveTo(
            Enemy.Detection.Target.GlobalPosition
        );
    }

    public override void Exit()
    {
        Enemy.Movement.Stop();
    }
}