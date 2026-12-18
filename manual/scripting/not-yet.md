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
| Predicting physics objects in multiplayer (vehicles moved by a Rigidbody) | Not yet. Players' characters are predicted (see [Prediction and lag compensation](networking-prediction.md)). A vehicle can be run by the server with its driver's inputs, and its driver sees it a round trip late (see [Vehicles](networking-prediction.md#vehicles-and-other-objects-the-server-runs)). |
| Drawing far terrain from its coarse copies | Not yet. [Big terrains](../components/terrain-streaming.md) stream their samples and collision, but drawing still sends every tile to the graphics card once (about 1.8 GB for 12 x 12 km at 1 m). Use 2 m between samples, or a smaller map, for players with less graphics memory. |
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
