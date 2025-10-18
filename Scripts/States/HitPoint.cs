using ErisMono.Scripts.Core;
using Godot;

namespace ErisMono.Scripts.States;

[GlobalClass]
public partial class HitPoint: State
{
    [Export] public float MaxHitPoint { get; private set; } = 1;
}