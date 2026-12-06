# The script lifecycle

The engine calls a component's lifecycle methods at set moments while the game plays. You override the ones you need
as `protected override void Name()`, and leave the rest out. None of them run in edit mode.

## The methods

| Method | When it runs |
| --- | --- |
| `Awake()` | Once, when the component's GameObject first becomes active in the hierarchy: at Play for objects that are active then, otherwise later, when the object is activated or the component is added. Runs even if the component itself is disabled. |
| `OnEnable()` | Each time the component becomes active and enabled: right after `Awake`, and again whenever it is re-enabled or its object is re-activated. |
| `Start()` | Once, just before the component's first `FixedUpdate` or `Update`, and only once it is enabled. |
| `FixedUpdate()` | At a fixed rate, 60 times a second by default, independent of the frame rate: zero, one or several times per frame, always before `Update`. Physics code goes here. |
| `Update()` | Once per frame. Most game code goes here. |
| `LateUpdate()` | Once per frame, after every `Update`. For things that must follow what others did this frame, such as a camera following a player. |
| `OnDisable()` | When the component stops being active and enabled: it is disabled, its object is deactivated or destroyed, or the game stops. |
| `OnDestroy()` | Once, when the component or its object is destroyed, or when the game stops. Only if `Awake` ran. |

Physics adds messages for collisions, triggers and joints (`OnCollisionEnter`, `OnTriggerEnter`, `OnJointBreak` and
the rest). They are covered in [Collisions, triggers and raycasts](physics.md).

## One frame, in order

```
Play pressed
    Awake      every component on every active object
    OnEnable   every enabled component on every active object

Each frame
    Start           components that have not started yet
    Fixed steps (as many as the time since the last frame covers, often 0 or 1):
        FixedUpdate
        physics step
        OnCollision... / OnTrigger... / OnJointBreak messages from that step
    Update
    coroutines (see Coroutines)
    tweens
    LateUpdate
    coroutines waiting for Wait.EndOfFrame
    destruction requested this frame: OnDisable, then OnDestroy
    world positions are brought up to date, then the frame is drawn

Stop pressed
    OnDisable, then OnDestroy, for every running component
```

At Play, every object gets its `Awake` before any object gets its `OnEnable`, and every `Awake` and `OnEnable` comes
before the first `Start`. The order *between* components (which object's `Update` runs first) is not specified: do
not depend on it. If one component must run after another, put its code in `LateUpdate`.

A component that overrides none of `FixedUpdate`, `Update` and `LateUpdate` is never visited per frame, so it costs
nothing while it waits.

## Which method for what

**Awake: set up the component itself.** Make lists, read values from your own GameObject. Other objects may not have
had their `Awake` yet.

**Start: connect to others.** By `Start`, every object that was in the scene at Play has had its `Awake` and
`OnEnable`, so other components are ready to be asked things.

**OnEnable / OnDisable: subscribe and unsubscribe.** Anything you hook up in `OnEnable` (an event, a registration in
a list) undo in `OnDisable`, so a disabled component leaves nothing behind.

**Update: per-frame game logic.** Reading one-frame input such as `WasPressedThisFrame` must happen here: a frame
can run no fixed step at all, so `FixedUpdate` could miss the press.

**FixedUpdate: physics.** Forces on a Rigidbody, anything that must run at a steady rate. Inside `FixedUpdate`,
`Time.DeltaTime` is the fixed step, so the same movement code is correct in both methods.

**LateUpdate: follow-ups.** Cameras that follow, things that copy another object's final position for the frame.

```csharp
using System.Numerics;
using Mantra.Engine;

// Shows where each method fits. Attach it to an object with a Rigidbody.
public class LifecycleExample : Component
{
    public float JumpSpeed { get; set; } = 5f;

    private Rigidbody? _body;
    private bool _jumpRequested;
    private int _frames;

    protected override void Awake()
    {
        // Our own object: always safe to look at here.
        _body = GameObject.GetComponent<Rigidbody>();
    }

    protected override void OnEnable()
    {
        _frames = 0;
    }

    protected override void Update()
    {
        _frames++;

        // One-frame input belongs in Update; remember it for the next fixed step.
        if (Input.Action("Jump").WasPressedThisFrame)
            _jumpRequested = true;
    }

    protected override void FixedUpdate()
    {
        if (_jumpRequested && _body is not null)
        {
            _body.AddForce(new Vector3(0f, JumpSpeed, 0f), ForceMode.VelocityChange);
            _jumpRequested = false;
        }
    }

    protected override void OnDisable()
    {
        _jumpRequested = false;
    }
}
```

## Enabling and disabling

Every component has an `Enabled` property (the checkbox on its header in the Properties panel). A disabled component
gets no `Start`, `FixedUpdate`, `Update`, `LateUpdate` or physics messages, and `OnDisable` runs when it is switched
off. Its properties can still be read and set.

A whole GameObject can be switched off with `SetActive(false)`: then none of its components run, and neither do any of
its children's. See [GameObjects and components](gameobjects.md).

```csharp
using Mantra.Engine;

// Blinks a light on and off: pick an object with a Light in the inspector.
public class Blinker : Component
{
    public Light? Target { get; set; }
    public float Interval { get; set; } = 0.5f;

    private float _timer;

    protected override void Update()
    {
        if (Target is null)
            return;

        _timer += Time.DeltaTime;
        if (_timer >= Interval)
        {
            _timer -= Interval;
            Target.Enabled = !Target.Enabled;
        }
    }
}
```

## Constructors

Do not use a constructor for setup: when it runs, the component is not attached yet, so `GameObject`, `Transform` and
`Scene` are not set. Use `Awake` or `Start` instead. Field initializers (`= 90f`) are fine: they only set values.

## Static fields start fresh at every Play

Each time Play starts in the editor, every static field in your scripts goes back to its starting value, as if the
game had just been launched: `static int s_best = 10;` is 10 again and `static readonly List<Enemy> s_all = new();`
is a new, empty list. A built game starts fresh anyway, so this makes the editor match it: data cached by one play
can not leak into the next.

For data that is slow to make and never changes during play, mark the field, or the whole class, with
`[KeepBetweenPlays]`:

```csharp
using Mantra.Engine;

public static class Words
{
    // Read once per editor session, not at every Play.
    [KeepBetweenPlays] public static string[]? Dictionary;

    // Starts at 0 every Play.
    public static int WordsFound;
}
```

Only fields that are not `readonly` can be kept one by one; mark the class to keep its `readonly` fields too. Statics
of generic classes are not reset. A static constructor that throws while being run again is reported in the Console,
and that class keeps what it had.

## Exceptions

If a lifecycle method throws, the editor logs it to the Console as an error with the object, the component, the
method and the stack trace (double-click it to open the line that threw), and the game carries on: the other
components still run, and the same method is called again next time.

## While paused

While the game is paused, no `Start`, `FixedUpdate`, `Update` or `LateUpdate` runs, and `Time.DeltaTime` is 0.
