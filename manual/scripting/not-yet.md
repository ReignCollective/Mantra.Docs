# Not in Mantra yet

Mantra is young. These features are not in the engine yet; they are worth knowing about before you plan a game
feature around them. The second column says what to do today.

| Feature | What to do today |
| --- | --- |
| Tags | Find objects by name or component instead (see [Finding objects](gameobjects.md#finding-objects-in-the-scene)). |
| Mouse-over and click messages on objects | Raycast from the camera yourself. |
| Header attributes for the inspector | None yet (`[Group]`, `[ToolTip]` and `[Range]` exist: see [Inspector fields](inspector-fields.md)). |
| Gamepad rumble, several gamepads | None yet. (Locking and hiding the cursor: see [The mouse cursor](cursor.md).) |
| Animation | Not in the engine yet. (Audio and particles are in: see [Audio Source and Audio Listener](../components/audio.md) and [Particle System](../components/particle-system.md).) |
| Sound around corners, echoes and reverb | Not yet. [Acoustics](../components/acoustics.md) muffles sound through walls; paths around corners and room sound come next. |
| Networking for large worlds | Coming next: sending each player only what is near it, for many players in a big world. Servers, joining, choosing who gets in, networked objects, synced values, calls between scripts, smooth movement, testing several players from the editor, testing on a bad connection and dedicated servers are in: see [Networking](networking.md). |
| UI keyboard and gamepad navigation, text fields, scroll views | Coming next; canvases, images, text, buttons, toggles, sliders and layouts are in: see [Game UI](../components/ui.md), [UI controls](../components/ui-controls.md) and [UI layout](../components/ui-layout.md). |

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
