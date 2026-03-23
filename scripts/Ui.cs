using Godot;
using System;

public partial class Ui : Control
{
    private ProgressBar _expBar;
    private Label _levelLabel;
    private Label _healthLabel;

    public override void _Ready()
    {
        _expBar = GetNodeOrNull<ProgressBar>("ProgressBar");
        _levelLabel = GetNodeOrNull<Label>("Label");
        _healthLabel = GetNodeOrNull<Label>("HealthLabel");
    }

    public void UpdateUI(int exp, int maxExp, int level, int health, int maxHealth)
    {
        if (_expBar != null)
        {
            _expBar.MinValue = 0;
            _expBar.MaxValue = maxExp;
            _expBar.Value = exp;
        }

        if (_levelLabel != null)
            _levelLabel.Text = "Nivel " + level;

        if (_healthLabel != null)
            _healthLabel.Text = "Vida: " + health + "/" + maxHealth;
    }
}