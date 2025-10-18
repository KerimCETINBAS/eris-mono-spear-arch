
# 🗡️ SPEAR Architecture (State → Processor → Entity → Action → Replicator)

**Minimal Godot-native ECS architecture** — zero external frameworks, fully deterministic, and built entirely using Godot Nodes and Resources.

---

## 🧠 Core Philosophy

SPEAR provides a **unidirectional data flow**:

```

[Input / Signals]
↓
Replicator
↓
Entity
↓
Action
↓
State
↓
Processor
↓
(Visuals / Physics / Animation)

````

Each layer has a **single responsibility** and communicates *only downward*.  
There are **no circular dependencies** — this keeps the game loop predictable and testable.

---

## ⚙️ Layers Overview

| Layer | Role | Description |
|-------|------|--------------|
| **State** | Data | A `Resource` that holds pure game data. Think of it as a “component” in ECS. |
| **Processor** | System (Output) | Observes `State` and mirrors its changes onto the scene (animations, transforms, visuals, etc). |
| **Entity** | Composition Root | Owns States, connects Processors and Replicators, and provides context for Actions. Entities do **not** perform logic — they coordinate. |
| **Action** | Mutator | The only layer that mutates State. Actions are simple, deterministic, and side-effect-free (when possible). |
| **Replicator** | System (Input) | Reacts to input or external signals, invokes Actions, or updates State based on events. |

---

## 🏗️ Example: Simple Input Flow

### 🧩 `Entity`

```csharp
[GlobalClass]
public partial class Entity : Node2D
{
    [Export] public Array<State> States = [];

    public T? GetState<T>() where T : State
    {
        return States.OfType<T>().FirstOrDefault();
    }
}
````

Entities know their **States**, but can reach **Actions, Processors, or Replicators** through the node tree if needed.

---

### 🎮 `KeyboardReplicator`

```csharp
[GlobalClass]
public sealed partial class KeyboardReplicator : Replicator
{
    public override void _Process(double delta)
    {
        if (Entity.GetState<VelocityState>() is not { } velocityState)
            return;

        var x = Input.GetAxis(Keybindings.MoveLeft, Keybindings.MoveRight);
        velocityState.Direction = new Vector2(x, 0);

        base._Process(delta);
    }
}
```

Replicators react to **input** or **events** and update `State` through safe, directional flow.

---

### 🧱 `Processor`

```csharp
[GlobalClass]
public sealed partial class VelocityProcessor : Processor
{
    
    [Export] public CharacterBody2D Body { get; set; }
    
    public override void _PhysicsProcess(double delta)
    {
        if (Entity.GetState<VelocityState>() is not { } velocityState)
            return;

        Body.Velocity = velocityState.Direction * velocityState.Speed;
        Body.MoveAndSlide();
    }
}
```

Processors **mirror state into the world** — updating transforms, animations, or VFX.

---

### 💾 `State`

```csharp
[GlobalClass]
public partial class VelocityState : State
{
    [Export] public float Speed = 200f;
    public Vector2 Direction;
}
```

States are **pure data containers** — simple and reusable.

---

## 💡 Why SPEAR?

* **Godot-native** — no external ECS library, just Nodes and Resources
* **Simple** — easily built with a few lines of code
* **Deterministic** — data flows one way only
* **Debuggable** — clear ownership of who mutates what
* **Flexible** — you can hot-swap Processors or States in the Inspector
* **Extendable** — works well for both local and networked play

---

## 🧩 Design Notes

* **Entity** is the only node that knows its States.
* **States** never access input or the scene tree.
* **Processors** and **Replicators** discover Entities dynamically via `GetNode()` or parent references.
* **Actions** are the only code allowed to mutate `State` — everything else is read-only.
* The data flow is **forward-only** — no backflow from Processor → Replicator.

---

## 🧭 Future Goals

* Add Action examples (attack, jump, ability systems)
* Create visual debugging overlays for State flow
* Add test harness for deterministic simulation
* Explore multiplayer replication using Replicators

---

## 📁 Project Structure

```
Scripts/
├── Actions/
├── Entities/
├── Processors/
├── Replicators/
└── States/
Scenes/
└── PlayerCharacter.tscn
```

Each folder represents one of the SPEAR layers — simple, clean, and scalable.

---

### 💬 In Short

> **SPEAR = Godot-flavored ECS** — a lightweight, directional architecture for modular, testable gameplay systems.
