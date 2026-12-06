# Time

Scripts read the game clock through the static `Time` class: `Time.DeltaTime`, `Time.ElapsedTime` and the rest.

**The clock belongs to the world.** A running game is a [world](scenes.md): one or more scenes loaded together,
sharing one clock, one update loop and one physics simulation. Play starts the clock at zero and Stop throws it away;
pausing pauses every scene in the world. `Time` reads the clock of the world whose code is running, so every script
in every loaded scene sees the same time. The same values are on the world itself (`Scene.World.DeltaTime` and so on)
and, as a shortcut, on each scene (`Scene.DeltaTime`), for code that holds a scene and is not running inside it, such
as editor tools. Outside a playing world, `Time` reads zero.

| Property | What it is |
| --- | --- |
| `Time.DeltaTime` | Seconds this frame covers. Inside `FixedUpdate` it is the fixed step instead, so the same code works in both. 0 while paused. |
| `Time.ElapsedTime` | Seconds since Play: the sum of every frame's delta time. |
| `Time.FrameCount` | Frames played since Play (1 during the first frame). Paused frames do not count; frames at time scale 0 do. |
| `Time.FixedDeltaTime` | Seconds per fixed step (1/60 by default). Settable, kept between 0.001 and 1. |
| `Time.FixedTime` | Game time of the latest fixed step, in seconds since Play: a whole number of steps. |
| `Time.MaximumDeltaTime` | The most game time one frame may advance the fixed steps by (0.1 s by default). Settable. |
| `Time.FixedStepsThisFrame` | How many fixed steps the latest frame ran: 0 at high frame rates, several at low ones. |
| `Time.IsInFixedStep` | True while `FixedUpdate` runs. |
| `Time.InterpolationFactor` | How far this frame is between the last fixed step and the next one, from 0 to 1. |
| `Time.IsPlaying`, `Time.IsPaused` | Whether the game is playing, and whether it is paused. |
| `Time.TimeScale` | How fast game time runs: 1 normal, 0.5 slow motion, 0 stopped. Settable, 0 to 100, back to 1 at every Play. |
| `Time.UnscaledDeltaTime` | Real seconds this frame covers, whatever the time scale. 0 while paused. |
| `Time.UnscaledElapsedTime` | Real seconds played since Play, whatever the time scale (pauses not counted). |

## Moving at a steady speed

Frames are not all the same length. Multiply any per-second amount by `Time.DeltaTime` and the speed is the same at
30, 60 or 240 frames per second:

```csharp
using System.Numerics;
using Mantra.Engine;

// Moves forward at a fixed speed, and slides between two points with a sine wave.
public class Mover : Component
{
    public float MetersPerSecond { get; set; } = 2f;
    public float SwayWidth { get; set; } = 1f;
    public float SwaysPerSecond { get; set; } = 0.5f;

    private float _distance;

    protected override void Update()
    {
        // Per-second speed times frame length: frame-rate independent.
        _distance += MetersPerSecond * Time.DeltaTime;

        // Something that depends on the time itself: use ElapsedTime.
        float sway = MathF.Sin(Time.ElapsedTime * SwaysPerSecond * MathF.Tau) * SwayWidth;

        Transform.LocalPosition = new Vector3(sway, 0f, _distance);
    }
}
```

## Timers and cooldowns

A float that counts down is all a timer needs:

```csharp
using Mantra.Engine;

// Fire, with a cooldown between shots, and a burst limit that refills over time.
public class Weapon : Component
{
    public float Cooldown { get; set; } = 0.25f;
    public int MaxAmmo { get; set; } = 6;
    public float ReloadSeconds { get; set; } = 1.5f;

    public int Ammo { get; set; } = 6;      // public, so you can watch it in the inspector while playing

    private float _cooldownLeft;
    private float _reloadLeft;

    protected override void Update()
    {
        float dt = Time.DeltaTime;
        _cooldownLeft = MathF.Max(0f, _cooldownLeft - dt);

        // Refill one round each ReloadSeconds while not full.
        if (Ammo < MaxAmmo)
        {
            _reloadLeft -= dt;
            if (_reloadLeft <= 0f)
            {
                Ammo++;
                _reloadLeft = ReloadSeconds;
            }
        }

        if (Input.Action("Fire").IsPressed && _cooldownLeft <= 0f && Ammo > 0)
        {
            Ammo--;
            _cooldownLeft = Cooldown;
            _reloadLeft = ReloadSeconds;
            Shoot();
        }
    }

    private void Shoot()
    {
        // Spawn a projectile, play an effect...
    }
}
```

## Slow motion and pause menus

`Time.TimeScale` sets how fast game time runs. At 0.5 everything moves at half speed; at 0 game time stops, which is
how a pause menu freezes the game while the menu still works.

The time scale scales `DeltaTime` and `ElapsedTime`, how often `FixedUpdate` and physics run (at 0.5, half as many
fixed steps per real second, each the same length, so the simulation behaves the same, only slower),
[tweens](tweens.md) and particles. `Update` and `LateUpdate` still run every frame at any time scale, with a
`DeltaTime` of 0 when it is 0.

These keep real time: the game UI (buttons, fades, double clicks), sound (pitch is not changed), and anything that
uses `Time.UnscaledDeltaTime`. Use it for what should not slow down, such as menu animations.

```csharp
using Mantra.Engine;

// Escape pauses and unpauses; holding Shift slows the game to a crawl. The blinking marker keeps real time.
public class TimeControls : Component
{
    public GameObject? PausedMarker { get; set; }

    private bool _paused;
    private float _blink;

    protected override void Update()
    {
        if (Input.WasKeyPressed(KeyCode.Escape))
            _paused = !_paused;

        Time.TimeScale = _paused ? 0f : Input.IsKeyDown(KeyCode.LeftShift) ? 0.2f : 1f;

        if (PausedMarker is not null)
        {
            _blink += Time.UnscaledDeltaTime;
            PausedMarker.SetActive(_paused && _blink % 1f < 0.5f);
        }
    }
}
```

The editor's Pause button is separate: it stops everything, including real-time UI and sound, and the time scale is
left as the game set it.

## Fixed steps

`FixedUpdate` runs at a fixed rate, independent of the frame rate: by default 60 times per game second. Each frame,
the scene adds the frame's time to an accumulator and runs one fixed step for each whole step in there, then
`Update`. So at 144 fps most frames run no step; at 30 fps each frame runs two.

The physics simulation steps right after `FixedUpdate`, at the same rate. That makes `FixedUpdate` the place for
forces and anything else that must happen at a steady rate. `Rigidbody` objects are drawn blended between their last
two steps (see `Time.InterpolationFactor`), so motion is smooth at any frame rate.

A very long frame (a hitch, a breakpoint) advances the fixed steps by at most `Time.MaximumDeltaTime` (0.1 s by
default). The game slows down for that frame instead of running dozens of steps to catch up.

The project's step rate is set in **Settings > Time** (`ProjectSettings/Time.json`): **Fixed Rate (Hz)** (60 means
`FixedDeltaTime` = 1/60) and **Max Step (s)**. They apply at the next Play. A script can change
`Time.FixedDeltaTime` while playing.

## Counting time in FixedUpdate

Code in `FixedUpdate` can use `Time.DeltaTime` (it is the fixed step there) or `Time.FixedDeltaTime`; they are the
same inside it.

```csharp
using System.Numerics;
using Mantra.Engine;

// Pushes a Rigidbody up for a while after Jump is pressed, like a jetpack with limited fuel.
public class Jetpack : Component
{
    public float Thrust { get; set; } = 20f;          // m/s² of upward acceleration
    public float FuelSeconds { get; set; } = 2f;
    public float RefuelPerSecond { get; set; } = 0.5f;

    private Rigidbody? _body;
    private float _fuel;

    protected override void Awake()
    {
        _body = GameObject.GetComponent<Rigidbody>();
        _fuel = FuelSeconds;
    }

    protected override void FixedUpdate()
    {
        if (_body is null)
            return;

        float dt = Time.DeltaTime;   // the fixed step here

        if (Input.Action("Jump").IsPressed && _fuel > 0f)
        {
            _body.AddForce(new Vector3(0f, Thrust, 0f), ForceMode.Acceleration);
            _fuel -= dt;
        }
        else
        {
            _fuel = MathF.Min(FuelSeconds, _fuel + RefuelPerSecond * dt);
        }
    }
}
```

Reading a held action (`IsPressed`) in `FixedUpdate` is fine. One-frame input (`WasPressedThisFrame`) is not: read it
in `Update` and act on it at the next fixed step. See [The script lifecycle](lifecycle.md#which-method-for-what).

## Frame rate and vsync

`Graphics` sets how the game presents frames. Use it for an options menu:

<!-- fragment -->
```csharp
Graphics.VSync = false;            // takes effect next frame
Graphics.TargetFrameRate = 144;    // 0 = unlimited
float hz = Display.RefreshRate;    // the monitor's refresh rate, 0 when unknown
```

With vsync on, the frame rate never goes above the monitor's refresh rate, and a lower target caps it lower. With
vsync off, frames are shown as soon as they are ready (they may tear), and the target, when set, caps the rate.

The game starts with the project's **Settings > Graphics > Display** values (**VSync** and **Target FPS**). Changes made
from a script are not saved to the project; in the editor they last until Stop. [Graphics settings](graphics.md) has
the rest of the Graphics page, anti-aliasing included.

```csharp
using Mantra.Engine;

// Cycles the frame rate cap with the Interact action: unlimited, 30, 60, 120.
public class FrameRateCycler : Component
{
    private static readonly int[] Caps = [0, 30, 60, 120];
    private int _index;

    protected override void Update()
    {
        if (!Input.Action("Interact").WasPressedThisFrame)
            return;

        _index = (_index + 1) % Caps.Length;
        Graphics.TargetFrameRate = Caps[_index];
    }
}
```

## Waiting in a script

To wait inside a method (a second here, until something happens there), use a [coroutine](coroutines.md):
`yield return Wait.Seconds(1f)` follows the time scale, `Wait.RealSeconds` does not.
