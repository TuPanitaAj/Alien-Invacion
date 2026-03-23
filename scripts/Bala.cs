using Godot;
using System;

public partial class Bala : CharacterBody2D
{
    [Export] public float Speed = 500f;
    [Export] public int Damage = 1;

    private Vector2 _direction = Vector2.Right;
    private float _lifeTime = 2f;

    public void SetDirection(Vector2 direction)
    {
        _direction = direction.Normalized();
        Rotation = _direction.Angle();
    }

    public override void _PhysicsProcess(double delta)
    {
        var collision = MoveAndCollide(_direction * Speed * (float)delta);

        if (collision != null)
        {
            if (collision.GetCollider() is Alien alien)
                alien.TakeDamage(Damage);

            if (collision.GetCollider() is AlienRapido alienRapido)
                alienRapido.TakeDamage(Damage);

            if (collision.GetCollider() is AlienResistente alienResistente)
                alienResistente.TakeDamage(Damage);

            QueueFree();
            return;
        }

        _lifeTime -= (float)delta;
        if (_lifeTime <= 0f)
            QueueFree();
    }
}