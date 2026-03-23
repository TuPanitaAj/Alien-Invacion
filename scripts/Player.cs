using Godot;
using System;

public partial class Player : CharacterBody2D
{
    [Export] public float Speed = 200f;
    [Export] public PackedScene BulletScene;
    [Export] public float ShootCooldown = 0.6f;
    [Export] public int MaxHealth = 10;

    public int Experience = 0;
    public int Level = 1;
    public int ExperienceToLevelUp = 10;

    private int _currentHealth;
    private float _shootTimer = 0f;

    private AnimatedSprite2D _sprite;
    private Ui _ui;

    private string _lastDirection = "front";
    private bool _facingLeft = false;

    private int _currentWeapon = 1; // 1 pistola, 2 escopeta

    public override void _Ready()
    {
        _currentHealth = MaxHealth;

        _sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _ui = GetTree().CurrentScene.GetNodeOrNull<Ui>("CanvasLayer/Control");

        _sprite.FlipH = false;
        _sprite.Play("idle_front");

        if (_ui != null)
            _ui.UpdateUI(Experience, ExperienceToLevelUp, Level, _currentHealth, MaxHealth);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Input.IsKeyPressed(Key.Key1))
            _currentWeapon = 1;

        if (Input.IsKeyPressed(Key.Key2))
            _currentWeapon = 2;

        Vector2 direction = Vector2.Zero;

        if (Input.IsActionPressed("ui_right"))
            direction.X += 1;
        if (Input.IsActionPressed("ui_left"))
            direction.X -= 1;
        if (Input.IsActionPressed("ui_down"))
            direction.Y += 1;
        if (Input.IsActionPressed("ui_up"))
            direction.Y -= 1;

        direction = direction.Normalized();

        Velocity = direction * Speed;
        MoveAndSlide();

        UpdateAnimation(direction);

        _shootTimer -= (float)delta;
        if (_shootTimer <= 0f)
        {
            ShootAtClosestEnemy();
            _shootTimer = ShootCooldown;
        }
    }

    private void UpdateAnimation(Vector2 direction)
    {
        if (direction == Vector2.Zero)
        {
            if (_lastDirection == "side")
            {
                _sprite.FlipH = _facingLeft;
                _sprite.Play("idle_side");
            }
            else if (_lastDirection == "back")
            {
                _sprite.FlipH = false;
                _sprite.Play("idle_back");
            }
            else
            {
                _sprite.FlipH = false;
                _sprite.Play("idle_front");
            }

            return;
        }

        if (Mathf.Abs(direction.X) > Mathf.Abs(direction.Y))
        {
            _lastDirection = "side";
            _facingLeft = direction.X < 0;

            _sprite.FlipH = _facingLeft;
            _sprite.Play("run_side");
        }
        else
        {
            _sprite.FlipH = false;

            if (direction.Y > 0)
            {
                _lastDirection = "front";
                _sprite.Play("run_front");
            }
            else
            {
                _lastDirection = "back";
                _sprite.Play("run_back");
            }
        }
    }

    private void ShootAtClosestEnemy()
    {
        var enemies = GetTree().GetNodesInGroup("enemies");

        if (enemies.Count == 0 || BulletScene == null)
            return;

        Node2D closest = null;
        float minDist = float.MaxValue;

        foreach (Node node in enemies)
        {
            if (node is Node2D enemy)
            {
                float dist = GlobalPosition.DistanceTo(enemy.GlobalPosition);
                if (dist < minDist)
                {
                    minDist = dist;
                    closest = enemy;
                }
            }
        }

        if (closest == null)
            return;

        Vector2 shootDirection = (closest.GlobalPosition - GlobalPosition).Normalized();

        if (_currentWeapon == 1)
        {
            SpawnBullet(shootDirection);
        }
        else if (_currentWeapon == 2)
        {
            SpawnBullet(shootDirection);
            SpawnBullet(shootDirection.Rotated(Mathf.DegToRad(12)));
            SpawnBullet(shootDirection.Rotated(Mathf.DegToRad(-12)));
        }
    }

    private void SpawnBullet(Vector2 direction)
    {
        var bulletNode = BulletScene.Instantiate();
        if (bulletNode is not Bala bala)
            return;

        GetTree().CurrentScene.AddChild(bala);
        bala.GlobalPosition = GlobalPosition;
        bala.SetDirection(direction);
    }

    public void TakeDamage(int amount)
    {
        _currentHealth -= amount;

        if (_currentHealth < 0)
            _currentHealth = 0;

        if (_ui != null)
            _ui.UpdateUI(Experience, ExperienceToLevelUp, Level, _currentHealth, MaxHealth);

        if (_currentHealth <= 0)
        {
            GD.Print("GAME OVER");
            GetTree().ReloadCurrentScene();
        }
    }

    public void AddExperience(int amount)
    {
        Experience += amount;

        if (Experience >= ExperienceToLevelUp)
        {
            Experience = 0;
            Level++;

            Speed += 4f;
            ShootCooldown -= 0.02f;
            MaxHealth += 1;
            _currentHealth += 1;

            if (_currentHealth > MaxHealth)
                _currentHealth = MaxHealth;

            if (ShootCooldown < 0.25f)
                ShootCooldown = 0.25f;

            ExperienceToLevelUp += 2;
        }

        if (_ui != null)
            _ui.UpdateUI(Experience, ExperienceToLevelUp, Level, _currentHealth, MaxHealth);
    }
}