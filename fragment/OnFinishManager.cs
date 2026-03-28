using Godot;
using System;
using YarnSpinnerGodot;
public enum OnFinishAction
{
    None,
    HideUI
}
public partial class OnFinishManager : Node2D
{
    [Export] public DialogueRunner dialogueRunner;
    [Export] public Control DialogueUI;
    [Export] public OnFinishAction onFinishAction;
    public override void _Ready()
    {
        dialogueRunner.onDialogueComplete += DialogueComplete;
        dialogueRunner.onDialogueStart += () => DialogueUI.Visible = true;
    }
    private void DialogueComplete()
    {
        switch (onFinishAction)
        {
            case OnFinishAction.None:
                break;
            case OnFinishAction.HideUI:
                DialogueUI.Visible = false;
                break;

        }
    }
}
