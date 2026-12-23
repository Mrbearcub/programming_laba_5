using Godot;
using System;

[GlobalClass]
public partial class MoveComponent : Node
{
    [Export] public float Speed { get; set; } = 120f;
    [Export] public CharacterBody2D Body { get; set; }

    public void Move(Vector2 direction)
    {
        Body.Velocity = direction.Normalized() * Speed;
        Body.MoveAndSlide();
    }

    public void MoveTo(Vector2 target)
    {
        Vector2 direction = target - Body.GlobalPosition;
        Move(direction);
    }

    public void MoveAway(Vector2 target)
    {
        Vector2 direction = Body.GlobalPosition - target;
        Move(direction);
    }

    public void Stop()
    {
        Body.Velocity = Vector2.Zero;
    }
}
