using Godot;
using System;

public partial class VehicleController : VehicleBody3D
{
    [Export] public float MaxEngineForce = 300.0f;
    [Export] public float MaxBrakeForce = 20.0f;
    [Export] public float MaxSteerAngle = 0.5f;

    private VehicleWheel3D _frontLeftWheel;
    private VehicleWheel3D _frontRightWheel;

    public bool IsDriven = false;

    public override void _Ready()
    {
        _frontLeftWheel = GetNode<VehicleWheel3D>("WheelFL");
        _frontRightWheel = GetNode<VehicleWheel3D>("WheelFR");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (!IsDriven)
        {
            EngineForce = 0;
            Brake = 5.0f;
            return;
        }

        float steerInput = Input.GetAxis("ui_right", "ui_left");
        float throttleInput = Input.GetAxis("ui_down", "ui_up");

        Steering = Mathf.Lerp(Steering, steerInput * MaxSteerAngle, (float)delta * 5.0f);
        
        if (throttleInput > 0)
        {
            EngineForce = throttleInput * MaxEngineForce;
            Brake = 0;
        }
        else if (throttleInput < 0)
        {
            EngineForce = throttleInput * (MaxEngineForce * 0.5f);
            Brake = 0;
        }
        else
        {
            EngineForce = 0;
            Brake = 2.0f;
        }
    }
}
