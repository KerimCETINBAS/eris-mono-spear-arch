using ErisMono.Scripts.Core;
using Godot;

namespace ErisMono.Scripts.States;

[GlobalClass]
public partial class VelocityState: State
{
    private Vector2 _velocity;
    [Export] public float SpeedFactor = 100f;
    [Export] public Vector2 Direction { 
        get => _velocity;
        set => _velocity = value.IsNormalized() ? value : value.Normalized();
    } 
    
    public Vector2 GetVelocity() => _velocity * SpeedFactor;
}