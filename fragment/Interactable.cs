using Godot;
using System;
using System.ComponentModel;

public partial class Interactable : Node3D
{
    [Export]
    public Area3D _interactionPromptArea;
    [Export]
    public Node3D _interactionPoint;
    [Export] public Area3D _buttonArea;
    public override void _Ready()
    {
        GetViewport().PhysicsObjectPicking = true;
        _interactionPoint.Visible = false;
        _interactionPromptArea.BodyEntered += OnBodyEntered;
        _interactionPromptArea.BodyExited += OnBodyExited;
        _interactionPromptArea.InputRayPickable = true;
        _interactionPromptArea.MouseEntered += () => GD.Print("Hovered");
        _interactionPromptArea.MouseExited += () => GD.Print("Unhovered");
        _buttonArea.InputRayPickable = true;
        _buttonArea.MouseEntered += () => GD.Print("Hovered");
        _buttonArea.MouseExited += () => GD.Print("Unhovered");

    }

    private void OnBodyEntered(Node body)
    {
        if (body is not Player)
            return;
        GD.Print("Player entered interaction area.");
        _interactionPoint.Visible = true;
    }

    private void OnBodyExited(Node body)
    {
        if (body is not Player)
            return;
        GD.Print("Player exited interaction area.");
        _interactionPoint.Visible = false;
        OnUnhovered();
    }
    public void OnHovered()
    {
        if (_interactionPoint.Visible)
        {
            GD.Print("Hovered");
            _interactionPoint.Scale = new Vector3(1.2f, 1.2f, 1.2f); // Enlarge the interaction point for visual feedback
        }

    }
    public bool IsCurrentlyInteractable()
    {
        return _interactionPoint.Visible;
    }
    public void OnUnhovered()
    {
        GD.Print("Unhovered");
        _interactionPoint.Scale = new Vector3(1f, 1f, 1f); // Reset the scale of the interaction point

    }
    [Signal] public delegate void PressedEventHandler();

    public void OnClicked()
    {
        if (_interactionPoint.Visible)
        {
            GD.Print("Clicked");
            EmitSignal(SignalName.Pressed);

        }
    }
}
