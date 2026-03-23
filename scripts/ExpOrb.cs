using Godot;
using System;

public partial class ExpOrb : Area2D
{
    [Export] public int ExpValue = 1;

    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node body)
    {
        if (body is Player player)
        {
            player.AddExperience(ExpValue);
            QueueFree();
        }
    }
}