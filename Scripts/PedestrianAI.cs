using Godot;
using System;

public partial class PedestrianAI : CharacterBody3D
{
    [Export] public float WalkSpeed = 2.0f;
    private Vector3 _targetDirection;
    private RandomNumberGenerator _rng = new RandomNumberGenerator();
    private float _changeTimer = 0.0f;

    public override void _Ready()
    {
        _rng.Randomize();
        PickNewDirection();
    }

    public override void _PhysicsProcess(double delta)
    {
        _changeTimer -= (float)delta;
        if (_changeTimer <= 0)
        {
            PickNewDirection();
        }

        Vector3 velocity = _targetDirection * WalkSpeed;
        if (!IsOnFloor()) velocity.Y -= 9.8f * (float)delta;

        Velocity = velocity;
        MoveAndSlide();

        if (velocity.LengthSquared() > 0.1f)
        {
            LookAt(GlobalPosition + new Vector3(velocity.X, 0, velocity.Z), Vector3.Up);
        }
    }

    private void PickNewDirection()
    {
        float angle = _rng.RandfRange(0, Mathf.Tau);
        _targetDirection = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)).Normalized();
        _changeTimer = _rng.RandfRange(3.0f, 7.0f);
    }
}
