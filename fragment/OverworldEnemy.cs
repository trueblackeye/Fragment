using Godot;
using System;

public partial class OverworldEnemy : Area3D
{
    [Export] public float BattleCooldown = 2.0f;
    private bool _onCooldown = false;
    private Timer _cooldownTimer;
    private float blinkDuration = 0.2f;
    private Timer _blinkTimer;

    public override void _Ready()
    {
        _cooldownTimer = new Timer();
        _cooldownTimer.OneShot = true;
        _cooldownTimer.WaitTime = BattleCooldown;
        _cooldownTimer.Timeout += ResetCooldown;
        _blinkTimer = new Timer();
        _blinkTimer.OneShot = false;
        _blinkTimer.WaitTime = blinkDuration;
        _blinkTimer.Timeout += Blink;
        AddChild(_cooldownTimer);
        AddChild(_blinkTimer);
        //BodyEntered += OnBodyEntered;
    }
    private void OnBodyEntered(Node3D body)
    {
        if (_onCooldown) return;
        GD.Print("Enemy area entered by: " + body.Name);
        if (body is Player)
        {
            _onCooldown = true;
            SetDeferred("monitoring", false);  // deferred instead of direct assignment
            GD.Print("Player entered enemy area, starting battle...");
            GetTree().Root.GetNode<TestLevel>("TestLevel").CallDeferred("StartBattle");
            _cooldownTimer.Start();  // Start the cooldown timer
            _blinkTimer.Start();  // Start the blink timer to indicate cooldown
        }
    }
    private void ResetCooldown()
    {
        _onCooldown = false;
        SetDeferred("monitoring", true);
        GD.Print("Enemy area cooldown ended, monitoring re-enabled.");
    }
    private void Blink()
    {
        if (!_onCooldown)
        {
            _blinkTimer.Stop();
            Visible = true; // Ensure visibility is reset when not on cooldown\
            return;
        }
        Visible = !Visible;

    }
}
