using Godot;
using System;

public abstract partial class State : Node
{
    public StateMachine Machine { get; set; }

    public virtual void Enter() { }

    public virtual void Process(double delta) { }

    public virtual void Exit() { }
}