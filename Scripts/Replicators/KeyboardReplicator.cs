using ErisMono.Scripts.Constants;
using ErisMono.Scripts.Core;
using ErisMono.Scripts.States;
using Godot;

namespace ErisMono.Scripts.Replicators;

[GlobalClass]
public sealed partial class KeyboardReplicator: Replicator
{
    public override void _Process(double delta)
    {
        if (Entity.GetState<VelocityState>() is not { } velocityState) return;
        
        var x = Input.GetAxis(Keybindings.MoveLeft, Keybindings.MoveRight);
        
        velocityState.Direction = new Vector2(x, 0);
        
        base._Process(delta);
    }
}