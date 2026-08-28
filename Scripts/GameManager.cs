using Godot;
using System;

public partial class GameManager : Node3D
{
    private Player _player;
    private VehicleController _vehicle;
    private Camera3D _followCam;

    public override void _Ready()
    {
        _player = GetNode<Player>("Player");
        _vehicle = GetNode<VehicleController>("Vehicle");
        _followCam = GetNode<Camera3D>("FollowCamera");
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_accept"))
        {
            ToggleVehicleEntry();
        }
    }

    private void ToggleVehicleEntry()
    {
        if (!_player.IsInVehicle)
        {
            float dist = _player.GlobalPosition.DistanceTo(_vehicle.GlobalPosition);
            if (dist < 4.0f)
            {
                _player.IsInVehicle = true;
                _player.Visible = false;
                _vehicle.IsDriven = true;
            }
        }
        else
        {
            _player.IsInVehicle = false;
            _player.Visible = true;
            _player.GlobalPosition = _vehicle.GlobalPosition + (_vehicle.Transform.Basis.X * 2.0f);
            _vehicle.IsDriven = false;
        }
    }

    public override void _Process(double delta)
    {
        if (_player.IsInVehicle)
        {
            _followCam.GlobalPosition = _followCam.GlobalPosition.Lerp(_vehicle.GlobalPosition + new Vector3(0, 4, 7), (float)delta * 5.0f);
            _followCam.LookAt(_vehicle.GlobalPosition, Vector3.Up);
        }
        else
        {
            _followCam.GlobalPosition = _followCam.GlobalPosition.Lerp(_player.GlobalPosition + new Vector3(0, 3, 5), (float)delta * 5.0f);
            _followCam.LookAt(_player.GlobalPosition + Vector3.Up, Vector3.Up);
        }
    }
}
