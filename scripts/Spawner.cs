using Godot;
using System;

public partial class Spawner : Node2D
{
    [Export] public PackedScene AlienScene;
    [Export] public PackedScene AlienRapidoScene;
    [Export] public PackedScene AlienResistenteScene;
    [Export] public float SpawnTime = 2f;

    private float _timer = 0f;
    private RandomNumberGenerator _rng = new RandomNumberGenerator();

    public override void _Ready()
    {
        _rng.Randomize();
    }

    public override void _Process(double delta)
    {
        _timer -= (float)delta;

        if (_timer <= 0f)
        {
            SpawnEnemy();
            _timer = SpawnTime;
        }
    }

    private void SpawnEnemy()
    {
        Godot.Collections.Array<PackedScene> enemies = new();

        if (AlienScene != null) enemies.Add(AlienScene);
        if (AlienRapidoScene != null) enemies.Add(AlienRapidoScene);
        if (AlienResistenteScene != null) enemies.Add(AlienResistenteScene);

        if (enemies.Count == 0)
            return;

        int index = _rng.RandiRange(0, enemies.Count - 1);
        var enemy = enemies[index].Instantiate<Node2D>();

        GetTree().CurrentScene.AddChild(enemy);
        enemy.GlobalPosition = GetSpawnOutsideScreen();
    }

    private Vector2 GetSpawnOutsideScreen()
    {
        var player = GetTree().CurrentScene.GetNodeOrNull<Node2D>("player");
        if (player == null)
            return Vector2.Zero;

        float distance = 450f;
        int side = _rng.RandiRange(0, 3);

        float x = player.GlobalPosition.X;
        float y = player.GlobalPosition.Y;

        switch (side)
        {
            case 0:
                x += _rng.RandfRange(-300f, 300f);
                y -= distance;
                break;
            case 1:
                x += _rng.RandfRange(-300f, 300f);
                y += distance;
                break;
            case 2:
                x -= distance;
                y += _rng.RandfRange(-200f, 200f);
                break;
            case 3:
                x += distance;
                y += _rng.RandfRange(-200f, 200f);
                break;
        }

        return new Vector2(x, y);
    }
}