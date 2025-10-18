using Godot;

namespace ErisMono.Scripts.Core;

[GlobalClass]
public abstract partial class Replicator: Node
{
    [Export] public required Entity Entity { get; set; }
}