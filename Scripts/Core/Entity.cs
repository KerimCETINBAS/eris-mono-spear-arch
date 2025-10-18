using System.Linq;
using Godot;
using Godot.Collections;

namespace ErisMono.Scripts.Core;

[GlobalClass]
public partial class Entity: Node2D
{
    [Export] public Array<State> States = [];

    public T? GetState<T>() where T : State
    {
        return States.OfType<T>().FirstOrDefault();
    }
}