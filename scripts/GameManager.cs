using Godot;
using System;

public partial class GameManager : Node
{
    private float _timeLeft = 300f;
    private Label _timeLabel;
    private Spawner _spawner;

    public override void _Ready()
    {
        _timeLabel = GetTree().CurrentScene.GetNodeOrNull<Label>("CanvasLayer/Control/TimeLabel");
        _spawner = GetTree().CurrentScene.GetNodeOrNull<Spawner>("Spawner");

        UpdateTimerText();
    }

    public override void _Process(double delta)
    {
        if (_timeLeft <= 0)
            return;

        _timeLeft -= (float)delta;

        if (_timeLeft < 0)
            _timeLeft = 0;

        UpdateTimerText();
        UpdateDifficulty();

        if (_timeLeft <= 0)
        {
            GD.Print("TIEMPO TERMINADO");
        }
    }

    private void UpdateTimerText()
    {
        if (_timeLabel == null)
            return;

        int minutes = (int)_timeLeft / 60;
        int seconds = (int)_timeLeft % 60;
        _timeLabel.Text = $"{minutes:00}:{seconds:00}";
    }

    private void UpdateDifficulty()
    {
        if (_spawner == null)
            return;

        float elapsed = 300f - _timeLeft;

        if (elapsed > 240f)
            _spawner.SpawnTime = 0.6f;
        else if (elapsed > 180f)
            _spawner.SpawnTime = 0.9f;
        else if (elapsed > 120f)
            _spawner.SpawnTime = 1.2f;
        else if (elapsed > 60f)
            _spawner.SpawnTime = 1.5f;
        else
            _spawner.SpawnTime = 2f;
    }
}