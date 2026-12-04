# Time

Mantra keeps time per scene: everything is on the `Scene` your component is in (the `Scene` property). There is no
global `Time` class.

| Property | What it is |
| --- | --- |
| `Scene.DeltaTime` | Seconds this frame covers. Inside `FixedUpdate` it is the fixed step instead, so the same code works in both. 0 while paused. |
| `Scene.ElapsedTime` | Seconds since Play: the sum of every frame's delta time. |
| `Scene.FixedDeltaTime` | Seconds per fixed step (1/60 by default). Settable, kept between 0.001 and 1. |
| `Scene.FixedTime` | Game time of the latest fixed step, in seconds since Play: a whole number of steps. |
| `Scene.MaximumDeltaTime` | The most game time one frame may advance the fixed steps by (0.1 s by default). Settable. |
| `Scene.FixedStepsThisFrame` | How many fixed steps the latest frame ran: 0 at high frame rates, several at low ones. |
| `Scene.IsInFixedStep` | True while `FixedUpdate` runs. |
| `Scene.InterpolationFactor` | How far this frame is between the last fixed step and the next one, from 0 to 1. |
| `Scene.IsPlaying`, `Scene.IsPaused` | Whether the scene is playing, and whether it is paused. |

## Moving at a steady speed

Frames are not all the same length. Multiply any per-second amount by `Scene.DeltaTime` and the speed is the same at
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
        _distance += MetersPerSecond * Scene.DeltaTime;

        // Something that depends on the time itself: use ElapsedTime.
        float sway = MathF.Sin(Scene.ElapsedTime * SwaysPerSecond * MathF.Tau) * SwayWidth;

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
        float dt = Scene.DeltaTime;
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

## Fixed steps

`FixedUpdate` runs at a fixed rate, independent of the frame rate: by default 60 times per game second. Each frame,
the scene adds the frame's time to an accumulator and runs one fixed step for each whole step in there, then
`Update`. So at 144 fps most frames run no step; at 30 fps each frame runs two.

The physics simulation steps right after `FixedUpdate`, at the same rate. That makes `FixedUpdate` the place for
forces and anything else that must happen at a steady rate. `Rigidbody` objects are drawn blended between their last
two steps (see `Scene.InterpolationFactor`), so motion is smooth at any frame rate.

A very long frame (a hitch, a breakpoint) advances the fixed steps by at most `Scene.MaximumDeltaTime` (0.1 s by
default). The game slows down for that frame instead of running dozens of steps to catch up.

The project's step rate is set in **Settings > Time** (`ProjectSettings/Time.json`): **Fixed Rate (Hz)** (60 means
`FixedDeltaTime` = 1/60) and **Max Step (s)**. They apply at the next Play. A script can change
`Scene.FixedDeltaTime` while playing.

## Counting time in FixedUpdate

Code in `FixedUpdate` can use `Scene.DeltaTime` (it is the fixed step there) or `Scene.FixedDeltaTime`; they are the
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

        float dt = Scene.DeltaTime;   // the fixed step here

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

`Display` sets how the game presents frames. Use it for an options menu:

<!-- fragment -->
```csharp
Display.VSync = false;            // takes effect next frame
Display.TargetFrameRate = 144;    // 0 = unlimited
float hz = Display.RefreshRate;   // the monitor's refresh rate, 0 when unknown
```

With vsync on, the frame rate never goes above the monitor's refresh rate, and a lower target caps it lower. With
vsync off, frames are shown as soon as they are ready (they may tear), and the target, when set, caps the rate.

The game starts with the project's **Settings > Graphics > Display** values (**VSync** and **Target FPS**). Changes made from a script are not saved to the
project; in the editor they last until Stop.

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
        Display.TargetFrameRate = Caps[_index];
    }
}
```

## Not here yet

There is no time scale (Unity's `Time.timeScale`) for slow motion, and no real-time clock that keeps running while the
game is paused. For a real-time clock, `System.Diagnostics.Stopwatch` works.
