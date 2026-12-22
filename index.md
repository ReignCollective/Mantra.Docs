# Mantra

Mantra is a game engine and editor written in C#. It renders with clustered Forward+ on Vulkan, simulates physics
with Jolt, and runs your game code as C# scripts.

This manual is about making games with it, mostly through scripts.

## Where to start

- New to Mantra scripting? Read [Your first script](manual/scripting/first-script.md), then
  [The script lifecycle](manual/scripting/lifecycle.md).
- Used another engine before? [Not in Mantra yet](manual/scripting/not-yet.md) lists what is not here yet, and the
  things that may surprise you.
- Looking up a component? [Components](manual/components/index.md) has a page for each, with every property and
  working examples.

## Scripting guides

| Page | What it covers |
| --- | --- |
| [Scripting overview](manual/scripting/index.md) | What a script is, where scripts live, how they build |
| [Your first script](manual/scripting/first-script.md) | Write a component, add it to an object, tune it in the inspector |
| [The script lifecycle](manual/scripting/lifecycle.md) | `Awake`, `Start`, `Update`, `FixedUpdate` and friends: when each runs |
| [GameObjects and components](manual/scripting/gameobjects.md) | Finding, adding, creating, destroying, parenting, activating |
| [Inspector fields](manual/scripting/inspector-fields.md) | Which values are saved and shown, references to other objects, attributes |
| [Time](manual/scripting/time.md) | Delta time, fixed steps, timers, pausing, frame rate |
| [Input](manual/scripting/input.md) | Input actions, bindings, keyboard, mouse and gamepad |
| [Vectors and rotations](manual/scripting/math.md) | Coordinates, `Vector3`, `Quaternion`, Euler angles, turning to face things |
| [Noise](manual/scripting/noise.md) | Smooth random patterns for terrain, textures and motion: fractal, ridged, warped, cellular |
| [Collisions, triggers and raycasts](manual/scripting/physics.md) | Physics messages, queries and layers |
| [Not in Mantra yet](manual/scripting/not-yet.md) | Missing features, workarounds, and surprises |

## Components

| Component | What it does |
| --- | --- |
| [Transform](manual/components/transform.md) | Position, rotation, scale and the parent/child hierarchy |
| [Mesh Renderer](manual/components/mesh-renderer.md) | Draws a mesh with a material |
| [Camera](manual/components/camera.md) | What the player sees: lens, exposure and screen effects |
| [Light](manual/components/light.md) | Directional, point and spot lights, in physical units, with shadows |
| [Rigidbody](manual/components/rigidbody.md) | Makes an object a physics body |
| [Colliders](manual/components/colliders.md) | Box, Sphere, Capsule, Cylinder and Mesh colliders, triggers |
| [Character Controller](manual/components/character-controller.md) | Walks a player or creature through the world |
| [Joints](manual/components/joints.md) | Fixed, Ball, Hinge, Slider and Distance joints |
| [Motion Path](manual/components/motion-path.md) | Moves an object smoothly along a path of nodes |
| [Probe Volume and Reflection Probe](manual/components/probes.md) | Baked indirect light and reflections |
| [Interior Volume](manual/components/interior-volume.md) | Dark rooms in buildings, without baking |

## Editor

| Page | What it covers |
| --- | --- |
| [Projects and bringing in files](manual/editor/projects.md) | Opening and making projects with the system's file browser, Import Files |
| [Hiding and locking objects in the Scene view](manual/editor/scene-visibility.md) | The Hierarchy's eye and pointer buttons |
| [Interface size and high-DPI displays](manual/editor/interface-size.md) | The editor on 125%, 150% and 200% displays, UI Zoom and Text Size |

## Tools

| Page | What it covers |
| --- | --- |
| [Rendering from the command line](manual/tools/render.md) | `mrender`: a scene to a PNG with no editor or window |
| [Counting GPU work](manual/tools/gpu-work.md) | Per-pass pixels, vertices and compute counts that are the same on every GPU |
| [Built-in test scenes](manual/tools/test-scenes.md) | Scenes made for measuring, and changing their settings from the command line |
