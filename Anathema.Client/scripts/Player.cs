using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float MoveSpeed { get; set; } = 200.0f;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 direction = Input.GetVector(
            negativeX: "move_left",
            positiveX: "move_right",
            negativeY: "move_up",
            positiveY: "move_down"
        );

        Velocity = direction * MoveSpeed;

        MoveAndSlide();
    }
}