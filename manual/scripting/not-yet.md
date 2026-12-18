# Not in Mantra yet

Mantra is young. These features are not in the engine yet; they are worth knowing about before you plan a game
feature around them. The second column says what to do today.

| Feature | What to do today |
| --- | --- |
| Tags | Find objects by name or component instead (see [Finding objects](gameobjects.md#finding-objects-in-the-scene)). |
| Mouse-over and click messages on objects | Raycast from the camera yourself. |
| Header attributes for the inspector | None yet (`[Group]`, `[ToolTip]` and `[Range]` exist: see [Inspector fields](inspector-fields.md)). |
| Gamepad rumble, several gamepads | None yet. (Locking and hiding the cursor: see [The mouse cursor](cursor.md).) |
| Sound around corners, echoes and reverb | Not yet. [Acoustics](../components/acoustics.md) muffles sound through walls; paths around corners and room sound come next. |
| Multiplayer prediction and lag compensation | Not yet. A player can move its own character with no delay (**Owner** authority: see [Players that move themselves](networking.md#players-that-move-themselves)), and the server keeps where things were, for your own checks (see [Where things were](networking-large-worlds.md#where-things-were)). |
| Joining a player's game over the internet without router setup | Not yet. Games on the local network are found by themselves (see [Hosting and finding games](networking-hosting.md)). Over the internet, the host forwards its **Port** on its router, or the game runs a [dedicated server](networking.md#dedicated-servers). |

## Things that may surprise you

- **A destroyed object is not `null`.** A reference to a destroyed GameObject or component stays a normal reference:
  check `IsDestroyed`. See [Destroying objects](gameobjects.md#destroying-objects-and-components).
- **Lifecycle methods are real overrides**: `protected override void Update()`, checked by the compiler, not found by
  name. A component that does not override `Update`, `FixedUpdate` or `LateUpdate` costs nothing per frame.
- **Public properties show in the inspector**, not only public fields. See [Inspector fields](inspector-fields.md).
- **`Instantiate` belongs to the scene**: `Scene.Instantiate(prefab, position, rotation)`. See
  [Prefabs](prefabs.md#spawning-prefabs-from-a-script).
- **The clock and physics belong to the world**, which every loaded scene shares. `Time.DeltaTime` reads the world's
  clock, and queries go through `Scene.Physics.Raycast(...)` (the world's physics, which sees every loaded scene);
  there is no global `Physics` class. See [Scenes and the world](scenes.md) and [Time](time.md).
- **Math is .NET's own** `System.Numerics`: `Vector3.UnitY` for up, `Length()` for a vector's length, angles in
  radians for `Quaternion.CreateFromAxisAngle`. See [Vectors and rotations](math.md).
- **`CharacterController.Move` takes a velocity** in m/s that it keeps until changed, not a distance for this frame.
- **Light intensities are physical**: lux and candela. See [Light](../components/light.md).
- **A sleeping Rigidbody's contacts end**, so `OnCollisionExit` runs when a body falls asleep. See
  [Collisions, triggers and raycasts](physics.md#collision-messages).
