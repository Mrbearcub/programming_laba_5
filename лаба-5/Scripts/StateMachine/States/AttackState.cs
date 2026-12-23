using Godot;
using System;

public partial class AttackState : EnemyState
{
    [Export] public State Chase { get; set; }
    [Export] public State Retreat { get; set; }

    [Export] public float RetreatThreshold { get; set; } = 0.25f;

    public override void Enter()
    {
        Enemy.SetVisualState("Attack", Colors.Red);
        Enemy.Movement.Stop();
    }

    public override void Process(double delta)
    {
        if (Enemy.Health.HealthRatio <= RetreatThreshold)
        {
            Machine.ChangeState(Retreat);
            return;
        }

        if (!Enemy.Detection.CanAttack())
        {
            Machine.ChangeState(Chase);
            return;
        }

        HealthComponent targetHealth = Enemy.Detection.Target.GetNodeOrNull<HealthComponent>("HealthComponent");

        Enemy.Combat.Attack(targetHealth);
    }

    public override void Exit()
    {
        Enemy.Movement.Stop();
    }
}