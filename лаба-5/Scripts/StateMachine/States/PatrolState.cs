using Godot;
using System;

public partial class PatrolState : EnemyState
{
    [Export] public Marker2D[] PatrolPoints { get; set; }
    [Export] public float ArrivalDistance { get; set; } = 10f;

    [Export] public State Chase { get; set; }
    [Export] public State Retreat { get; set; }
    [Export] public float RetreatThreshold { get; set; } = 0.25f;

    private int _currentPoint;

    public override void Enter()
    {
        Enemy.SetVisualState("Patrol", Colors.CornflowerBlue);
    }

    public override void Process(double delta)
    {
        if (Enemy.Health.HealthRatio <= RetreatThreshold)
        {
            Machine.ChangeState(Retreat);
            return;
        }

        if (Enemy.Detection.CanDetect())
        {
            Machine.ChangeState(Chase);
            return;
        }

        if (PatrolPoints == null || PatrolPoints.Length == 0)
            return;

        Vector2 target = PatrolPoints[_currentPoint].GlobalPosition;

        if (Enemy.GlobalPosition.DistanceTo(target) <= ArrivalDistance)
        {
            _currentPoint = (_currentPoint + 1) % PatrolPoints.Length;
            target = PatrolPoints[_currentPoint].GlobalPosition;
        }

        Enemy.Movement.MoveTo(target);
    }

    public override void Exit()
    {
        Enemy.Movement.Stop();
    }
}
