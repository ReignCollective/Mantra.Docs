# Mantra for Unity users

Mantra's scripting follows Unity's shape on purpose: components on GameObjects, `Awake`/`Start`/`Update`,
`GetComponent`, Rigidbodies, colliders and triggers, layers. If you know Unity, most of what you know carries over.
This page lists what is spelled differently, and what is not in Mantra yet.

## The same idea, spelled differently

### Scripts

| Unity | Mantra |
| --- | --- |
| `class Player : MonoBehaviour` | `class Player : Component` |
| `void Update() { }` (found by name) | `protected override void Update() { }` (a real override; the compiler checks it) |
| `transform`, `gameObject` | `Transform`, `GameObject` |
| `enabled` | `Enabled` |
| `gameObject.activeSelf`, `activeInHierarchy` | `GameObject.ActiveSelf`, `ActiveInHierarchy` |
| `Destroy(gameObject)` | `GameObject.Destroy()` or `Scene.Destroy(gameObject)` |
| `Destroy(component)` | `Scene.Destroy(component)` |
| `if (thing == null)` after it was destroyed | `if (thing.IsDestroyed)`: destroyed objects do not compare equal to `null` |
| `new GameObject("Name")` | `Scene.CreateGameObject("Name")` (there is no "current scene": use your component's `Scene`) |
| `GetComponent<T>()`, `TryGetComponent` | the same, on `GameObject`: `GameObject.GetComponent<T>()` |
| `GetComponents<T>()` | `GameObject.GetComponents(list)`, filling a list you pass |
| `transform.parent`, `SetParent`, `GetChild`, `childCount` | `Transform.Parent`, `SetParent`, `GetChild`, `ChildCount` |
| `[SerializeField]` | `[SerializeField]` |
| `[HideInInspector]`, `[NonSerialized]` | `[DontSerialize]` (or `[NonSerialized]` on a field) |
| Public fields show in the inspector | Public fields **and public `{ get; set; }` properties** show in the inspector |
| `Debug.Log`, `LogWarning`, `LogError`, `LogException`, `Debug.Assert` | the same names on `Mantra.Engine.Debug`; the context argument is a `GameObject` or a component. See [Logging and the Console](logging.md) |

### Time

| Unity | Mantra |
| --- | --- |
| `Time.deltaTime` | `Scene.DeltaTime` |
| `Time.fixedDeltaTime` | `Scene.FixedDeltaTime` |
| `Time.time` | `Scene.ElapsedTime` |
| `Time.fixedTime` | `Scene.FixedTime` |
| `Application.targetFrameRate`, `QualitySettings.vSyncCount` | `Display.TargetFrameRate`, `Display.VSync` |

### Math

Mantra uses `System.Numerics`, not types of its own.

| Unity | Mantra |
| --- | --- |
| `Vector3.forward`, `up`, `right`, `zero`, `one` | `Vector3.UnitZ`, `UnitY`, `UnitX`, `Zero`, `One` |
| `v.magnitude`, `v.sqrMagnitude` | `v.Length()`, `v.LengthSquared()` |
| `v.normalized` | `Vector3.Normalize(v)` |
| `Vector3.Distance`, `Dot`, `Cross`, `Lerp` | the same names |
| `Vector3.MoveTowards` | write it: see `DoorOpener` in [GameObjects and components](gameobjects.md#referencing-other-objects) |
| `Quaternion.Euler(x, y, z)` | `Euler.ToQuaternion(new Vector3(x, y, z))` (degrees, Unity's order) |
| `Quaternion.AngleAxis(degrees, axis)` | `Quaternion.CreateFromAxisAngle(axis, radians)`: radians, axis first |
| `rotation * vector` | `Vector3.Transform(vector, rotation)` |
| `a * b` (rotations) | `a * b`: the same order (b first, then a) |
| `Quaternion.LookRotation` | not built in: copy `Rotations.LookRotation` from [Vectors and rotations](math.md#turning-to-face-something) |
| `Mathf.Sin`, `Sqrt`, `PI` | `MathF.Sin`, `Sqrt`, `PI` |
| `Mathf.Clamp`, `Mathf.Clamp01` | `Math.Clamp(v, min, max)`, `Math.Clamp(v, 0f, 1f)` |
| `Mathf.Lerp` | `float.Lerp(a, b, t)` (unclamped) |
| `Mathf.Deg2Rad` | `MathF.PI / 180f` |
| `Random.Range(a, b)` | `Random.Shared.Next(a, b)` or `a + Random.Shared.NextSingle() * (b - a)` |

### Input

| Unity | Mantra |
| --- | --- |
| `Input.GetKeyDown(KeyCode.Space)` | `Input.WasKeyPressed(KeyCode.Space)` |
| `Input.GetKey(KeyCode.Space)` | `Input.IsKeyDown(KeyCode.Space)` |
| `Input.GetMouseButtonDown(0)` | `Input.WasMouseButtonPressed(MouseButton.Left)` |
| `Input.GetAxis("Horizontal")` | `Input.Action("Move").ReadVec2().X` |
| `Input.GetButtonDown("Jump")` | `Input.Action("Jump").WasPressedThisFrame` |
| Input System actions | `Input.Action("Name")`, defined in **Settings > Input** |

### Physics

| Unity | Mantra |
| --- | --- |
| `Physics.Raycast(...)` | `Scene.Physics.Raycast(...)` (physics is per scene) |
| `Physics.OverlapSphere`, `SphereCast`, `CheckSphere` | `Scene.Physics.OverlapSphere`, `SphereCast`, `CheckSphere` |
| `Physics.gravity` | `Scene.Physics.Gravity` |
| `rigidbody.velocity` / `linearVelocity` | `LinearVelocity` |
| `rigidbody.drag`, `angularDrag` | `LinearDamping`, `AngularDamping` |
| `rigidbody.isKinematic = true` | `Type = RigidbodyType.Kinematic` |
| `rigidbody.useGravity = false` | `GravityScale = 0f` |
| `rigidbody.constraints` | `FreezePositionX` ... `FreezeRotationZ` |
| `collision.relativeVelocity`, `contacts`, `gameObject` | `RelativeVelocity`, `Contacts`, `GameObject` |
| `CharacterController.Move(motion * Time.deltaTime)` | `CharacterController.Move(velocity)`: a velocity in m/s, kept until changed; do not multiply by delta time |
| `CharacterController.isGrounded` | `IsGrounded` |
| `HingeJoint`, `FixedJoint`, `ConfigurableJoint` | `HingeJoint`, `FixedJoint`, `BallJoint`, `SliderJoint`, `DistanceJoint` |
| `LayerMask.GetMask("A", "B")`, `NameToLayer` | the same |

### Rendering

| Unity | Mantra |
| --- | --- |
| `Camera.main` | The first enabled Camera in hierarchy order is the one the game uses; `SceneCameras.FindFirst(Scene)` returns it |
| `camera.fieldOfView` | `FieldOfViewDegrees` |
| `light.intensity` (arbitrary units) | `Intensity` in lux (directional) or candela (point, spot); see [Light](../components/light.md) |
| `renderer.material = m` | `MeshRenderer.Material = "Materials/Gold.mat"` (a reference to a material file) |
| `renderer.enabled` | `MeshRenderer.Enabled` |

## Things Mantra adds

- Inspector attributes `[ShowWhen]`, `[Advanced]`, `[Color]` and `[Asset(".ext")]`. See
  [Inspector fields](inspector-fields.md#attributes).
- `Scene.FindById(guid)`: every object has an ID that never changes.
- [Motion Path](../components/motion-path.md) for camera fly-throughs and moving things along curves.
- Lighting in physical units with physically based camera exposure, and a scene that is exactly black when it has no
  light.
- Non-allocating query overloads that take a `Span`, and per-frame cost only for components that override
  `Update`, `FixedUpdate` or `LateUpdate`.

## Not in Mantra yet

These are worth knowing before you plan a feature around them. The workaround column says what to do today.

| Unity feature | Workaround today |
| --- | --- |
| Prefabs and `Instantiate` | Build objects in code with `CreateGameObject` and `AddComponent`; `ModelInstances.Instantiate` for FBX models. |
| `GameObject.Find`, tags, `FindObjectsOfType` | Inspector references, or walk the hierarchy (`SceneSearch` in [GameObjects and components](gameobjects.md#finding-objects-in-the-scene)). |
| `GetComponentInChildren`, `GetComponentInParent` | Walk `GetChild` / `Parent` (`SceneSearch.FindInChildren`). |
| Coroutines (`StartCoroutine`, `yield return new WaitForSeconds`) | Timers in `Update` (see [Time](time.md#timers-and-cooldowns)). |
| `Invoke`, `InvokeRepeating` | Timers in `Update`. |
| `Time.timeScale` | None yet. |
| Loading another scene (`SceneManager.LoadScene`) | None for scripts yet. |
| `Transform.LookAt`, `Translate`, `Rotate` | Set `Position` and `Rotation`; `Rotations.LookRotation` in [Vectors and rotations](math.md). |
| `Camera.ScreenPointToRay`, `WorldToScreenPoint` | None yet. |
| `OnMouseDown`, `OnMouseEnter` | Raycast from the camera yourself. |
| Changing one renderer's material values (`renderer.material.color`) | Switch between material files. |
| `[Header]`, `[Tooltip]`, `[Range]` inspector attributes | None yet. |
| Editing arrays and lists in the inspector | Saved, but read-only in the inspector; set them from code. |
| Locking or hiding the cursor, gamepad rumble, several gamepads | None yet. |
| Audio, animation, particles, in-game UI | Not in the engine yet. |
