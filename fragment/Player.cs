using Godot;
using System;
using System.ComponentModel;
using YarnSpinnerGodot;
public partial class Player : CharacterBody3D
{
    [Export] public Control _SpeechUI;
    [Export] public DialogueRunner _dialogueRunner;
    bool _isInDialogue = false;

    [Export]
    public float _MaxSpeed = 20.0f;
    [Export]
    public float _MinSpeed = 1.0f;


    [Export]
    public float JumpVelocity = 4.5f;
    Vector3 LastVelocity = new Vector3(1, 0, 0);
    float rotationSpeed = 10f;
    [Export] public MeshInstance3D PlayerModel;
    [Export] bool _DebugEnabled = false;
    [Export] public float _MaxDistance = 10f;
    [Export] public float _MinDistance = 0.5f;
    private Area3D _hoveredArea = null;
    private StandardMaterial3D _debugPlayerMaterial;
    public override void _Ready()
    {
        if (PlayerModel == null)
        {
            GD.PrintErr("PlayerModel not assigned in the inspector!");
        }
        if (_SpeechUI == null)
        {
            GD.PrintErr("SpeechUI not assigned in the inspector!");
        }
        else
        {
            _SpeechUI.Visible = false;


            if (_dialogueRunner == null)
            {
                GD.PrintErr("DialogueRunner not Assigned in the inspector!");
            }
            else
            {
                _dialogueRunner.onDialogueStart += () => _isInDialogue = true;
                _dialogueRunner.onDialogueComplete += () => _isInDialogue = false;
            }
        }
        if (_DebugEnabled)
        {
            var minSphere = new MeshInstance3D();
            minSphere.Mesh = new SphereMesh { Radius = _MinDistance, Height = _MinDistance * 2 };
            StandardMaterial3D minMaterial = new StandardMaterial3D();
            minMaterial.AlbedoColor = new Color(1, 0, 0, 0.3f); // semi-transparent red
            minMaterial.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
            minSphere.MaterialOverride = minMaterial;
            AddChild(minSphere);
            var maxSphere = new MeshInstance3D();
            maxSphere.Mesh = new SphereMesh { Radius = _MaxDistance, Height = _MaxDistance * 2 };
            StandardMaterial3D maxMaterial = new StandardMaterial3D();
            maxMaterial.AlbedoColor = new Color(0, 1, 0, 0.3f); // semi-transparent green
            maxMaterial.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
            maxSphere.MaterialOverride = maxMaterial;
            AddChild(maxSphere);
            Godot.Vector3 spawnPosition = GlobalPosition; // Slightly above ground to prevent z-fighting
            spawnPosition.Y = 0.01f;
            maxSphere.GlobalPosition = spawnPosition; // Slightly above ground to prevent z-fighting
            minSphere.GlobalPosition = spawnPosition; // Slightly above ground to prevent z-fighting

        }
        StandardMaterial3D testMat = PlayerModel.GetActiveMaterial(0) as StandardMaterial3D;
        if (testMat != null)
        {
            testMat.AlbedoColor = new Color(0, 0, 1); // Start as blue (far)
            _debugPlayerMaterial = testMat;
        }
        else
        {
            GD.PrintErr("PlayerModel material is not a StandardMaterial3D or is null!");
        }

    }
    public override void _Process(double delta)
    {
        if (_isInDialogue)
            return; // Don't do any of this if we're in dialogue
        if (Input.IsActionPressed("click_screen") && !Input.IsActionJustPressed("click_screen"))
            return; // Don't do hover checks if we're clicking, to prevent interference with clicking on UI or interactables
        var camera = GetViewport().GetCamera3D();
        var mousePos = GetViewport().GetMousePosition();

        var rayOrigin = camera.ProjectRayOrigin(mousePos);
        var rayEnd = rayOrigin + camera.ProjectRayNormal(mousePos) * 1000f;

        var spaceState = GetWorld3D().DirectSpaceState;

        var query = PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd);
        query.CollisionMask = 1 << 14;
        query.CollideWithAreas = true;   // hit Area3D nodes
        query.CollideWithBodies = false;
        var result = spaceState.IntersectRay(query);
        if (result.Count > 0 && result["collider"].As<Area3D>() is Area3D area)
        {
            if (_hoveredArea != area)
            {
                if (area.GetOwner<Interactable>().IsCurrentlyInteractable() == false)
                {
                    _hoveredArea?.GetOwner<Interactable>().OnUnhovered(); // leaving old
                    _hoveredArea = null;
                }
                _hoveredArea?.GetOwner<Interactable>().OnUnhovered(); // leaving old
                _hoveredArea = area;
                _hoveredArea.GetOwner<Interactable>().OnHovered(); // entering new
            }
        }
        else if (_hoveredArea != null)
        {
            _hoveredArea.GetOwner<Interactable>().OnUnhovered();
            _hoveredArea = null;
        }
        bool clicked = Input.IsActionJustPressed("click_screen");
        if (clicked)
        {
            _hoveredArea?.GetOwner<Interactable>().OnClicked();
        }
    }
    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;

        // Add the gravity.
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }
        Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
        if (_hoveredArea != null)
            return;
        bool clicked = Input.IsActionPressed("click_screen");
        if (clicked)
        {
            GD.Print("Screen clicked, performing raycast...");
            Vector3? clickedPosition = RayCast();
            if (clickedPosition != null)
            {
                if (_DebugEnabled)//debug draw raycast hit position
                {
                    var sphere = new MeshInstance3D();
                    sphere.Mesh = new SphereMesh { Radius = 0.1f, Height = 0.2f };
                    GetTree().Root.AddChild(sphere);
                    sphere.GlobalPosition = clickedPosition.Value;

                    // Delete after 4 seconds
                    var timer = GetTree().CreateTimer(4.0);
                    timer.Timeout += () => sphere.QueueFree();
                }
                Vector3 direction = clickedPosition.Value - GlobalPosition;
                direction.Y = 0; // Keep movement horizontal
                float distance = direction.Length();
                if (distance < _MinDistance)
                {
                    velocity.X = 0;
                    velocity.Z = 0;
                    Velocity = velocity;
                    MoveAndSlide();
                    return; // Too close, don't move
                }
                float t = Mathf.Min(Mathf.InverseLerp(_MinDistance, _MaxDistance, distance), 1.0f);
                if (true)
                {
                    float red = Mathf.Clamp(1f - (t - 0.5f) * 2f, 0f, 1f);
                    float green = Mathf.Clamp(t * 2f, 0f, 1f);
                    _debugPlayerMaterial.AlbedoColor = new Color(red, green, 0); // Change player color based on distance to target (red = close, green = far)
                }
                GD.Print($"Clicked position: {clickedPosition.Value}, Distance: {distance}, Speed factor (t): {t}");
                float speed = Mathf.Lerp(_MinSpeed, _MaxSpeed, t);
                direction = direction.Normalized() * speed;
                velocity.X = direction.X;
                velocity.Z = direction.Z;


            }
            else
            {
                GD.Print("No valid click position found.");
            }
        }
        else
        {
            Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y));
            if (direction.Length() > 1)
                direction = direction.Normalized();
            if (direction != Vector3.Zero)
            {
                velocity.X = direction.X * _MaxSpeed;
                velocity.Z = direction.Z * _MaxSpeed;
            }
            else
            {
                velocity.X = Mathf.MoveToward(Velocity.X, 0, _MaxSpeed);
                velocity.Z = Mathf.MoveToward(Velocity.Z, 0, _MaxSpeed);
            }
        }
        Vector3 horizontalVelocity = new Vector3(velocity.X, 0, velocity.Z);
        if (horizontalVelocity.Length() > 0)
        {
            Vector2 last = new Vector2(LastVelocity.X, LastVelocity.Z);
            Vector2 target = new Vector2(horizontalVelocity.X, horizontalVelocity.Z);
            if (last.LengthSquared() < 0.0001f)
                last = target.Normalized();
            float maxRotationThisFrame = rotationSpeed * (float)delta;
            float angleToTarget = last.AngleTo(target);
            float clampedAngle = Mathf.Clamp(angleToTarget, -maxRotationThisFrame, maxRotationThisFrame);
            last = last.Rotated(clampedAngle).Normalized();
            LastVelocity = new Vector3(last.X, 0, last.Y);
            PlayerModel.LookAt(GlobalPosition + LastVelocity, Vector3.Up);
        }
        else
        {
            PlayerModel.LookAt(GlobalPosition + LastVelocity, Vector3.Up);
        }

        Velocity = velocity;
        MoveAndSlide();

    }
    public Godot.Vector3? RayCast()
    {
        var camera = GetViewport().GetCamera3D();
        var mousePos = GetViewport().GetMousePosition();

        // Convert mouse position to a ray
        var rayOrigin = camera.ProjectRayOrigin(mousePos);
        var rayEnd = rayOrigin + camera.ProjectRayNormal(mousePos) * 1000f; // 1000 = ray length

        var spaceState = GetWorld3D().DirectSpaceState;

        var query = PhysicsRayQueryParameters3D.Create(rayOrigin, rayEnd);
        query.CollisionMask = 1 << 15; // layer 16 (layers are 0-indexed in code)

        var result = spaceState.IntersectRay(query);

        if (result.Count > 0)
        {
            var hitPosition = (Vector3)result["position"];
            var hitNormal = (Vector3)result["normal"];
            var hitCollider = (Node)result["collider"];
            return hitPosition;

        }
        return null;
    }
    public DialogueRunner GetDialogueRunner()
    {
        if (_dialogueRunner == null)
        {
            GD.PrintErr("Player's DialogueRunner reference is missing!");
            return null;
        }
        return _dialogueRunner;
    }
}
