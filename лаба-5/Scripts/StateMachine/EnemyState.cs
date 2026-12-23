using Godot;
using System;

public abstract partial class EnemyState : State
{
    protected Enemy Enemy => (Enemy)Machine.Entity;
}