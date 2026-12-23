using Godot;
using System;

public partial class RetreatState : EnemyState
{
    [Export] public State Recovery { get; set; }
    [Export] public float MaxRetreatTime { get; set; } = 4f;

    private double _elapsedTime;

    public override void Enter()
    {
        Enemy.SetVisualState("Retreat", Colors.Purple);
        _elapsedTime = 0;
    }

    public override void Process(double delta)
    {
        _elapsedTime += delta;

        if (Enemy.Detection.IsSafe() || _elapsedTime >= MaxRetreatTime)
        {
            Machine.ChangeState(Recovery);
            return;
        }

        Enemy.Movement.MoveAway(
            Enemy.Detection.Target.GlobalPosition
        );
    }

    public override void Exit()
    {
        Enemy.Movement.Stop();
    }
}