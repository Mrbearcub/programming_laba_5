using Godot;
using System;

[GlobalClass]
public partial class StateMachine : Node
{
    [Export] public State InitialState { get; set; }

    public State CurrentState { get; private set; }

    public Node Entity { get; private set; }

    public override void _Ready()
    {
        Entity = GetParent();

        foreach (Node child in GetChildren())
        {
            if (child is State state)
            {
                state.Machine = this;
            }
        }

        ChangeState(InitialState);
    }

    public override void _PhysicsProcess(double delta)
    {
        CurrentState?.Process(delta);
    }

    public void ChangeState(State newState)
    {
        if (newState == null || newState == CurrentState)
            return;

        if (newState.Machine != this)
            return;

        CurrentState?.Exit();

        CurrentState = newState;

        CurrentState.Enter();
    }
}