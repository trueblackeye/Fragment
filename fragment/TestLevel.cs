using Godot;
using System;

public partial class TestLevel : Node3D
{
    [Export] public SubViewportContainer OverworldViewport;
    [Export] public SubViewportContainer BattleViewport;
    [Export] public Node3D OverworldRoot;
    [Export] public Node3D BattleRoot;
    [Export] public AnimationPlayer BattleTransition;
    public override void _Ready()
    {
        OverworldViewport.Visible = true;
        BattleViewport.Visible = false;
        BattleRoot.Visible = false;
        BattleRoot.ProcessMode = Node.ProcessModeEnum.Disabled;
    }
    public async void StartBattle()
    {
        // Play fade to black and wait for it to finish
        BattleTransition.Play("Fade_to_black");
        OverworldRoot.ProcessMode = Node.ProcessModeEnum.Disabled;
        GetTree().Paused = true;
        await ToSignal(BattleTransition, AnimationPlayer.SignalName.AnimationFinished);
        // Now safe to swap scenes
        OverworldRoot.Visible = false;
        OverworldViewport.Visible = false;
        BattleViewport.Visible = true;
        BattleRoot.Visible = true;


        // Fade back in and wait
        BattleTransition.Play("Fade_from_black");
        await ToSignal(BattleTransition, AnimationPlayer.SignalName.AnimationFinished);
        BattleRoot.ProcessMode = Node.ProcessModeEnum.Inherit;
        GetTree().Paused = false;
        // Battle is now fully visible and running
        GD.Print("Battle ready!");
    }
    public async void EndBattle()
    {
        // Play fade to black and wait for it to finish
        BattleTransition.Play("Fade_to_black");
        GetTree().Paused = true;
        await ToSignal(BattleTransition, AnimationPlayer.SignalName.AnimationFinished);

        // Now safe to swap scenes
        BattleRoot.ProcessMode = Node.ProcessModeEnum.Disabled;
        BattleRoot.Visible = false;
        BattleViewport.Visible = false;
        OverworldViewport.Visible = true;
        OverworldRoot.Visible = true;
        BattleTransition.Play("Fade_from_black");
        await ToSignal(BattleTransition, AnimationPlayer.SignalName.AnimationFinished);
        GetTree().Paused = false;
        OverworldRoot.ProcessMode = Node.ProcessModeEnum.Inherit;
    }
    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("start_battle"))
        {
            StartBattle();
        }
        if (Input.IsActionJustPressed("end_battle"))
        {
            EndBattle();
        }
    }
}
