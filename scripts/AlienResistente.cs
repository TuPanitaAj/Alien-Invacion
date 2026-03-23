using Godot;
using System;

public partial class AlienResistente : CharacterBody2D
{
    [Export] public float Speed = 70f;
    [Export] public int Health = 6;
    [Export] public int ContactDamage = 1;
    [Export] public PackedScene ExpOrbScene;

    private Node2D _player;
    private AnimatedSprite2D _sprite;
    private bool _isDead = false;
    private float _damageCooldown = 0f;

    public override void _Ready()
    {
        _player = GetTree().CurrentScene.GetNode<Node2D>("player");
        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _sprite.Play("idle");
        AddToGroup("enemies");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead || _player == null)
            return;

        _damageCooldown -= (float)delta;

        Vector2 direction = (_player.GlobalPosition - GlobalPosition).Normalized();
        Velocity = direction * Speed;
        MoveAndSlide();

        if (Velocity.Length() > 0)
            _sprite.Play("run");
        else
            _sprite.Play("idle");

        if (Velocity.X != 0)
            _sprite.FlipH = Velocity.X < 0;

        if (_player is Player player)
        {
            float distance = GlobalPosition.DistanceTo(player.GlobalPosition);

            if (distance < 25f && _damageCooldown <= 0f)
            {
                player.TakeDamage(ContactDamage);
                _damageCooldown = 1f;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return;

        Health -= damage;

        if (Health <= 0)
            Die();
    }

    private void Die()
    {
        _isDead = true;

        if (ExpOrbScene != null)
        {
            var orb = ExpOrbScene.Instantiate() as ExpOrb;
            if (orb != null)
            {
                GetTree().CurrentScene.AddChild(orb);
                orb.GlobalPosition = GlobalPosition;

                int randomXp = (int)GD.RandRange(1, 10);

                if (randomXp <= 6)
                    orb.ExpValue = 1;
                else if (randomXp <= 9)
                    orb.ExpValue = 2;
                else
                    orb.ExpValue = 3;
            }
        }

        QueueFree();
    }
}