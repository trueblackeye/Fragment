using Godot;
using System;

public partial class BattleScene : Node3D
{
    public void Flee()
    {
        GD.Print("Fleeing battle...");
        GetTree().Root.GetNode<TestLevel>("TestLevel").CallDeferred("EndBattle");
    }
}
