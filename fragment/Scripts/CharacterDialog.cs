using Godot;
using System;

public partial class CharacterDialog : Node
{
    // Export these so you can set them per-NPC in the Inspector
    [Export] public string YarnStartNode = "NpcName";

    private Player _player;

    private YarnSpinnerGodot.DialogueRunner _dialogueRunner;

    public override void _Ready()
    {
        _player = GetTree().GetFirstNodeInGroup("Player") as Player;
        _dialogueRunner = _player.GetDialogueRunner();
    }

    /// <summary>
    /// Call this when the player interacts with the NPC.
    /// </summary>
    public async void StartDialogue()
    {
        if (_dialogueRunner == null)
        {
            _dialogueRunner = _player.GetDialogueRunner();
            if (_dialogueRunner == null)
            {
                GD.PrintErr("CharacterDialogue: Player does not have a DialogueRunner!");
                return;
            }
            return;
        }

        if (_dialogueRunner.IsDialogueRunning)
        {
            GD.Print("Dialogue is already running.");
            return;
        }

        await _dialogueRunner.StartDialogue(YarnStartNode);
    }
}