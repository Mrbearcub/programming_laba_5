using Godot;
using System;

[GlobalClass]
public partial class HealthComponent : Node
{
    [Signal]
    public delegate void DiedEventHandler();

    [Export] public float MaxHealth { get; set; } = 100f;

    public float CurrentHealth { get; private set; }

    public float HealthRatio => CurrentHealth / MaxHealth;

    public bool IsDead => CurrentHealth <= 0;

    public override void _Ready()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || damage <= 0)
            return;

        CurrentHealth = Mathf.Clamp(
            CurrentHealth - damage, 0, MaxHealth
        );

        if (IsDead)
        {
            EmitSignal(SignalName.Died);
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0)
            return;

        CurrentHealth = Mathf.Clamp(
            CurrentHealth + amount, 0, MaxHealth
        );
    }
}