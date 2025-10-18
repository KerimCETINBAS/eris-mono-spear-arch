using ErisMono.Scripts.Core;
using ErisMono.Scripts.States;
using Godot;

namespace ErisMono.Scripts.Entities;

[GlobalClass]
public partial class PlayerCharacter: Entity
{
    public override void _Ready()
    {
        GD.Print("PlayerCharacter Hitpoint:", GetState<HitPoint>()?.MaxHitPoint);
        base._Ready();
    }
}