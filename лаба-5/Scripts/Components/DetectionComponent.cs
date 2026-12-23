using Godot;
using System;

[GlobalClass]
public partial class DetectionComponent : Node
{
    [Export] public float DetectionRadius { get; set; } = 250f;
    [Export] public float AttackRadius { get; set; } = 50f;
    [Export] public float SafeRadius { get; set; } = 350f;

    [Export] public Node2D Body { get; set; }

    public Node2D Target { get; private set; }

    public override void _Ready()
    {
        Target = GetTree()
            .GetFirstNodeInGroup("player") as Node2D;
    }

    public float GetDistance()
    {
        if (!GodotObject.IsInstanceValid(Target))
            return float.PositiveInfinity;

        return Body.GlobalPosition.DistanceTo(
            Target.GlobalPosition
        );
    }

    public bool CanDetect()
    {
        return GetDistance() <= DetectionRadius;
    }

    public bool CanAttack()
    {
        return GetDistance() <= AttackRadius;
    }

    public bool IsSafe()
    {
        return GetDistance() >= SafeRadius;
    }
}