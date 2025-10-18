
using ErisMono.Scripts.Core;
using ErisMono.Scripts.States;
using Godot;

namespace ErisMono.Scripts.Processors;

[GlobalClass]
public sealed partial class VelocityProcessor: Processor
{
    [Export] public required CharacterBody2D CharacterBody2D { get; set; }
    public override void _Process(double delta)
    {
        if (Entity.GetState<VelocityState>() is not { } velocityState) return;

        CharacterBody2D.Velocity = velocityState.GetVelocity();
        CharacterBody2D.MoveAndSlide();
        base._Process(delta);
    }
}