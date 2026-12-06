# Tweens

A tween changes something smoothly over a number of seconds: slides a tile into place, pops a button, fades a value.
`Tween` starts one in a single line, and the engine runs it every frame until it is done.

<!-- fragment -->
```csharp
Tween.Move(Transform, new Vector3(0f, 2f, 0f), 0.4f, Ease.OutBack);
```

That moves the object to (0, 2, 0) over 0.4 seconds, overshooting a little and settling back. Starting a tween is all
it takes: there is nothing to update yourself.

## Starting a tween

| Method | What it changes |
| --- | --- |
| `Tween.Move(transform, to, seconds, ease)` | The world position. |
| `Tween.MoveLocal(transform, to, seconds, ease)` | The position relative to the parent. |
| `Tween.Rotate(transform, to, seconds, ease)` | The world rotation (the shortest way round). |
| `Tween.RotateLocal(transform, to, seconds, ease)` | The rotation relative to the parent. |
| `Tween.Scale(transform, to, seconds, ease)` | The local scale. |
| `Tween.Value(from, to, seconds, apply, ease)` | Any `float`, `Vector2`, `Vector3`, `Vector4` (a color) or `Quaternion`: each frame's value goes to `apply`. |
| `Tween.Delay(seconds, action)` | Nothing: it calls `action` once, after `seconds`. |

The ease is optional (`Ease.OutQuad` if left out). A transform tween reads where the object is when it starts, so it
always goes from where things are to where you said.

## Settings

Each setting returns the tween, so they chain:

<!-- fragment -->
```csharp
Tween.Scale(Transform, Vector3.Zero, 0.25f, Ease.InBack)
    .After(1f)                                   // wait a second first
    .OnComplete(() => GameObject.Destroy());     // then remove the object
```

| Setting | What it does |
| --- | --- |
| `.After(seconds)` | Waits before starting. |
| `.WithEase(ease)` | Changes the easing curve. |
| `.OnComplete(action)` | Runs `action` when the tween finishes (not when it is stopped early). |
| `.Loop(count, mode)` | Plays `count` more times (`-1`: forever). `LoopMode.Restart` jumps back to the start; `LoopMode.PingPong` goes back and forth. |
| `.Unscaled()` | Runs on real time, so it keeps going while `Time.TimeScale` is 0 (a pause menu). |
| `.Owner(component)` | Stops the tween when that component's object is destroyed. Transform tweens are owned by their object already. |
| `a.Then(b)` | Holds tween `b` until `a` finishes, then starts it. Returns `b`, so `a.Then(b).Then(c)` reads in order. |

And on a running tween:

| Member | What it is |
| --- | --- |
| `IsPlaying` | True until it finishes or is stopped (also while it waits). |
| `Progress` | How far through it is, 0 to 1, before easing. |
| `Stop(complete: false)` | Stops it where it is. With `complete: true` it jumps to the end and runs `OnComplete`. |
| `Tween.StopAll(target, complete: false)` | Stops every tween on a transform (or an owner), for starting a new move without two fighting. |

## Eases

`Ease` names the curve: `In` starts slow, `Out` ends slow, `InOut` does both.

| Family | Feel |
| --- | --- |
| `Linear` | The same speed all the way. |
| `Quad`, `Cubic`, `Quart` | Gentle to strong acceleration (`OutQuad` is a good default). |
| `Sine` | Very gentle, for breathing and bobbing. |
| `Expo` | Sharp: very fast then very slow. |
| `Back` | Pulls back first (`In`), or overshoots and settles (`Out`). Good for pop-ins. |
| `Elastic` | Springs past the end and wobbles. |
| `Bounce` | Lands like a dropped ball (`OutBounce`). |

Your own code can use the same curves: `Easing.Evaluate(Ease.OutBack, t)` turns a 0 to 1 `t` into the eased amount.

## Examples

### A tile that slides and pops

```csharp
using System.Numerics;
using Mantra.Engine;

// Slides to a new spot when told to, then gives a little scale pop. A second move cancels the first.
public class Tile : Component
{
    public float SlideSeconds { get; set; } = 0.25f;

    public void SlideTo(Vector3 position)
    {
        Tween.StopAll(Transform);
        Transform.LocalScale = Vector3.One;

        Tween slide = Tween.Move(Transform, position, SlideSeconds, Ease.OutCubic);
        slide.Then(Tween.Scale(Transform, new Vector3(1.15f), 0.08f, Ease.OutQuad))
             .Then(Tween.Scale(Transform, Vector3.One, 0.15f, Ease.OutBack));
    }
}
```

### A pickup that bobs and spins forever

```csharp
using System.Numerics;
using Mantra.Engine;

public class Pickup : Component
{
    protected override void Start()
    {
        Vector3 start = Transform.LocalPosition;
        Tween.MoveLocal(Transform, start + new Vector3(0f, 0.25f, 0f), 1f, Ease.InOutSine)
            .Loop(-1, LoopMode.PingPong);

        Tween.Value(0f, 360f, 3f, degrees => Transform.LocalRotation = Rotations.AngleAxis(degrees, Vector3.UnitY), Ease.Linear)
            .Owner(this)
            .Loop();
    }
}
```

### A fade that ignores the pause

```csharp
using Mantra.Engine;

// A pause menu: stops game time and fades its panel in on real time, so the fade still plays at TimeScale 0.
public class PauseMenu : Component
{
    public CanvasGroup? Panel { get; set; }

    public void Open()
    {
        Time.TimeScale = 0f;
        if (Panel is null)
            return;

        Panel.GameObject.SetActive(true);
        Tween.Value(0f, 1f, 0.2f, a => Panel.Alpha = a).Owner(this).Unscaled();
    }

    public void Close()
    {
        Time.TimeScale = 1f;
        Panel?.GameObject.SetActive(false);
    }
}
```

## When tweens run

Tweens run once a frame after every `Update` and before `LateUpdate`, so a camera that follows in `LateUpdate` sees
where they put things. They run on game time: `Time.TimeScale` slows them down and pausing stops them, unless
`.Unscaled()` is set. A tween stops when its object is destroyed, and every tween stops when play stops.

Tweens only run while the game plays: starting one from the editor (or anywhere outside a playing world) throws.

## Waiting for a tween

A [coroutine](coroutines.md) can wait for a tween to finish with `yield return`, which makes a sequence read top to
bottom:

<!-- fragment -->
```csharp
yield return Tween.Move(Transform, target, 0.4f, Ease.OutBack);
yield return Wait.Seconds(1f);
yield return Tween.Scale(Transform, Vector3.Zero, 0.25f);
```

A tween that loops forever never finishes, so waiting for one waits until it is stopped.
