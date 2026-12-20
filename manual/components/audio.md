# Audio Source and Audio Listener

Sound in Mantra comes from **Audio Sources** and is heard through one **Audio Listener**. A source plays an audio clip
(a `.wav`, `.ogg` or `.mp3` file in the project). A positioned source is heard from where its GameObject is: it gets
quieter with distance, comes from the side it is on, and bends in pitch as it moves (the Doppler effect). A flat source
plays the same in both ears, for music and interface sounds.

Sound plays only while the game plays. The editor's Game view has a **Mute** button that silences the game without
stopping it.

## Audio clips

Drop `.wav` (PCM or float), `.ogg` (Ogg Vorbis) or `.mp3` files into the Assets panel. Selecting one shows what it is
in the Properties panel (channels, sample rate, length, memory), its import settings, and a **Play** button to hear it.

| Import setting | Default | Description |
| --- | --- | --- |
| Load Type | Auto | `Auto` decompresses clips up to 10 seconds long and streams longer ones. `Decompress on Load` decodes the whole clip into memory when it first plays: it costs memory (a 5 second mono clip is about 1 MB) and no CPU while playing. `Stream` reads the file a little ahead of where it plays: little memory, some CPU. Use it for music and long ambience. |
| Force Mono | off | Mixes every channel down to one. Positioned sounds are heard mono anyway. |
| Normalize | off | Changes the clip's volume when it loads so it measures **Target** loudness, keeping its peak at or below -1 dB. Normalize every clip of one kind (all effects, all music) to the same target and they play equally loud at the same source volume. |
| Target (LUFS) | -16 | The loudness Normalize aims for. -16 suits most game sound and music; ambience often sits lower, around -24. |

Under the settings, **Loudness** shows how loud the file is: its average loudness in LUFS (measured as broadcast
loudness meters do, so it follows what the ear hears rather than the highest sample) and its peak in dB (0 dB is the
most a file can hold). With Normalize on, **Gain** shows how much it changes the clip. Two clips that sound equally
loud read about the same LUFS, whatever their peaks.

Import settings are saved in the file's `.meta` file. Files with more than two channels play as stereo.

The engine also has a few built-in clips, made when first used, for prototypes and tests: `BuiltinAudioClips.Tone`,
`BuiltinAudioClips.Noise`, `BuiltinAudioClips.Blip`, `BuiltinAudioClips.Music` (a 4 second plucked tune that loops),
`BuiltinAudioClips.Birds` (8 seconds of breeze and birdsong that loops), `BuiltinAudioClips.River` (6 seconds of
rushing, bubbling water that loops) and `BuiltinAudioClips.Waterfall` (6 seconds of a waterfall's deep roar that
loops). They are made in code, so they are free to use anywhere.

## Audio Source

Add one with **Add Component > Audio > Audio Source**, or **Hierarchy > Create Audio > Audio Source**. When a
positioned source is selected, the Scene view draws its **Max Distance** as a sphere (silent outside it) and its
**Min Distance** as a dimmer one (full volume inside it).

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Clip` | `string` (asset) | `""` | The audio file it plays. |
| `Group` | `AudioGroup` | `SFX` | The mixer group it plays through: `SFX`, `Music`, `Voice`, `Ambient` or `UI`. Each group has a volume in Project Settings > Audio. |
| `Volume` | `float` | `1` | Loudness, 0 to 1. |
| `Pitch` | `float` | `1` | Playback speed: 2 is an octave up and twice as fast, 0.5 an octave down. 0.1 to 3. |
| `Loop` | `bool` | `false` | Starts over at the end. |
| `PlayOnStart` | `bool` | `true` | Starts playing by itself when the game starts (or when the source is created while playing), and again each time it is re-enabled during Play (its Enabled toggle or its GameObject turned back on). A source without it stays quiet when re-enabled: call `Play` again. |
| `Spatial` | `bool` | `true` | On: positioned. Off: the same in both ears (music, UI). The settings below only apply when on. |
| `MinDistance` | `float` | `1` | Full volume closer than this, in meters. |
| `MaxDistance` | `float` | `50` | Silent beyond this, in meters. Never less than `MinDistance`. |
| `Rolloff` | `AudioRolloff` | `Inverse` | `Inverse`: like real sound, half as loud each time the distance doubles past `MinDistance`, eased to exactly silent at `MaxDistance`. `Linear`: a straight line from full volume at `MinDistance` to silent at `MaxDistance`. |
| `Doppler` | `float` | `1` | How strongly motion bends its pitch, times the project's Doppler Scale. 0 turns it off. |
| `AlongSpline` | `AudioAlongSpline` | `Off` | `Off`: heard from the GameObject. `NearestPoint`: heard from the point of the [Spline](spline.md) on the same object nearest the listener, as far to the side as the curve's Width reaches, so one looping source covers a whole river, road or shoreline. On a [River](water.md#rivers) it is the nearest point of the water. See [Sound along a river](#sound-along-a-river). |
| `LoudnessFromRapids` | `float` | `0.5` | With **Along Spline** on a River: how much quieter it is where the river runs level than over rapids. 0 the same everywhere, 1 silent where it is level. 0 to 1. |
| `Spread` | `float` | `0` | Degrees the sound spreads over: 0 pans fully to one side, 360 is the same in both ears. Use it for big or nearby sources (a waterfall). |
| `Acoustics` | `bool` | `true` | When [Acoustics](acoustics.md) is on, walls between it and the listener muffle it. Off: always heard clearly. |
| `SourceRadius` | `float` | `0.5` | Under **Advanced**. How big the sound is for [Acoustics](acoustics.md), in meters. |
| `Priority` | `int` | `128` | Under **Advanced**. When more sounds play than Max Voices, those with higher numbers go silent first. 0 (most important) to 256. |

Sounds behind the listener lose a little treble, which helps tell front from back on headphones.

### Methods and run-time values

| Member | Description |
| --- | --- |
| `Play()` | Plays the clip from the start (stopping it first if it was playing). |
| `Stop()` | Stops the clip. One-shots play on. |
| `Pause()`, `UnPause()` | Holds the clip where it is, and carries on from there. |
| `PlayOneShot(clip, volumeScale, pitchScale)` | Plays a clip once on top of whatever the source plays, with the source's settings and position. `clip` is a file reference or an `AudioClip`. `volumeScale` multiplies the source's `Volume`, `pitchScale` its `Pitch` (2 is an octave up). Good for footsteps and impacts: a small random pitch keeps repeats from sounding mechanical. |
| `IsPlaying` | Whether its clip is playing (or paused). One-shots do not count. |
| `IsPaused` | Whether it was paused with `Pause()`. |
| `Time` | Seconds into the clip. Setting it while playing jumps there. |
| `Occlusion` | What [Acoustics](acoustics.md) lets through right now, per band (X low, Y mid, Z high): 1 when nothing is in the way. |
| `HeardFrom(listener)` | Where a listener at that point hears it from: the GameObject's position, or the nearest point along its Spline. |
| `LoadedClip` | The clip as loaded (`AudioClip`: `Length`, `Channels`, `SampleRate`, `IsStreamed`), or null when none is set or it is missing. |

### Sound along a river

A river, a road or a long shoreline is one sound heard from wherever it is nearest, not from one point. Put an Audio
Source on the object that has the [Spline](spline.md) (a River's Water object), give it a looping clip, and set
**Along Spline** to **Nearest Point**. The sound then comes from the point of the curve nearest the listener (on a
River, the nearest point of its water), so it is heard all along the river and never from its middle far away. Set
**Max Distance** to how far from the water it should still be heard.

On a River, **Loudness From Rapids** makes it louder over rapids and quieter where it runs level, from the River's own
**Rapids Slope**. The Scene view draws a selected source's spheres around the point nearest the Scene view's camera.

The sound comes from one point at a time, so a listener between two branches of a river hears the nearer one. For a
loud waterfall that should carry farther than the rest of the river, add a separate source there.

## Audio Listener

The ears. Positioned sounds are heard from where this GameObject is and the way it faces (its +X is the right ear). The
default scene puts one on the Main Camera. Keep exactly one in a scene: with none, positioned sounds are heard from the
world's origin and the Console says so; with several, the first one is used.

| Property | Type | Default | Description |
| --- | --- | --- | --- |
| `Volume` | `float` | `1` | A gain on everything the world plays, 0 to 1. |
| `MuffleUnderWater` | `bool` | `true` | While the listener is in a [Water](water.md), positioned sounds lose most of their treble and some of their loudness, eased in and out as it goes under and comes up. Sounds that are not positioned (music, the UI) stay as they are. |

`IsUnderWater` (at run time, not saved) is true while the listener is in a water and **Muffle Under Water** is on.

## Project Settings > Audio

Saved with the project in `ProjectSettings/Audio.json`. Changes are heard at once, also while playing.

| Setting | Default | Description |
| --- | --- | --- |
| Master Volume | 1 | Gain on every sound. |
| SFX, Music, Voice, Ambient, UI Volume | 1 | Gain on each mixer group. |
| Mute (each group) | off | Silences the group. |
| Max Voices | 64 | Sounds mixed at once. Beyond this, the least important (by `Priority`, then the quietest) go silent but keep their place in time, and come back when they matter again. |
| Doppler Scale | 1 | How strongly motion bends pitch, for every source. 0 turns the Doppler effect off. |
| Speed of Sound | 343 | Meters per second, for the Doppler effect. Lower it to exaggerate the effect. |
| Acoustics | off | Traces sound through the colliders, so sources behind walls are muffled. See [Acoustics](acoustics.md). |
| Quality | Medium | How much work Acoustics does. |

The page also has **Levels**: a meter for the whole mix (**Master**) and one per group, live while the game plays
(and while a clip's preview plays). The bar is the average level, the tick and number the peak, which turns red near
0 dB, where sound distorts. Use them to balance the groups: if the ambience reads louder than the music, turn its
group (or its clips' Normalize target) down.

## The Audio class

`Audio` is for sound that is not one source: group volumes, pausing, and sounds at a point.

| Member | Description |
| --- | --- |
| `Audio.PlayClipAt(clip, position, volume, group)` | Plays a clip once at a point in the world (heard from 1 m to 50 m). The sound stays where it started, even if what made it is destroyed. |
| `Audio.SetGroupVolume(group, volume)`, `Audio.GetGroupVolume(group)` | A group's volume, 0 to 1. Starts each Play at the project's setting; what scripts set is not saved. |
| `Audio.SetGroupMute(group, mute)`, `Audio.IsGroupMuted(group)` | Mutes a group. |
| `Audio.Volume` | A gain on everything on top of Master Volume, for a game's own volume slider. |
| `Audio.Paused` | Pauses every sound except the `UI` group: set it in a pause menu so its clicks still play. |
| `Audio.Metering`, `Audio.GetLevel(group)`, `Audio.MasterLevel` | How loud a group, or the whole mix, is right now, as an `AudioLevel`: `Peak` and `Rms` (0 to 1) and the same in decibels (`PeakDecibels`, `RmsDecibels`). Turn `Metering` on first (it costs a little); the editor keeps it on. For a game's own level meter or a visualizer. |
| `AudioLoudness.MeasureFile(path)`, `AudioLoudness.Measure(samples, channels, rate)` | A file's or samples' peak and loudness (LUFS), as the clip's import settings show them. |
| `clip.NormalizeGainDecibels` | How much Normalize changed a clip when it loaded (0 without it). |
| `Audio.RealVoices`, `Audio.VirtualVoices` | How many sounds were mixed, and how many played silently, in the last block. The Game view's Stats overlay shows them as **Sources**, in its **Audio** group. |

## Notes

- Mantra mixes sound itself, in C#, on its own audio thread, and plays it through SDL (the default sound device at
  48 kHz stereo). Volumes glide between frames, so changes and stops never click.
- Every property can be changed while playing; it is heard on the next frame. A new `Clip` is used by the next `Play()`.
- Pausing the game in the editor pauses its sounds; Stop ends them.
- The profiler's **Audio** category shows the main thread's sound work (`Audio.Update`), and the `Audio.MixBlock`
  counter how long the audio thread took to mix its last block. `--profile-scene audio --profile-play` profiles a
  scene of sources circling the listener.

## Examples

### Footsteps and a jump sound

```csharp
using Mantra.Engine;

// Plays a footstep every so often while the character walks, and a sound when it jumps. Put it on a GameObject with a
// Character Controller and an Audio Source (Spatial on, Play On Start off).
public class Footsteps : Component
{
    public string Step { get; set; } = "Sounds/Step.wav";
    public string JumpSound { get; set; } = "Sounds/Jump.wav";
    public float MetersPerStep { get; set; } = 0.7f;

    private AudioSource? _source;
    private CharacterController? _controller;
    private float _walked;
    private readonly System.Random _random = new();

    protected override void Awake()
    {
        _source = GameObject.GetComponent<AudioSource>();
        _controller = GameObject.GetComponent<CharacterController>();
    }

    protected override void Update()
    {
        if (_source is null || _controller is null)
            return;

        if (_controller.IsGrounded)
        {
            System.Numerics.Vector3 velocity = _controller.Velocity;
            _walked += new System.Numerics.Vector2(velocity.X, velocity.Z).Length() * Time.DeltaTime;
            if (_walked >= MetersPerStep)
            {
                _walked = 0f;
                _source.Pitch = 0.9f + (float)_random.NextDouble() * 0.2f;   // no two steps quite the same
                _source.PlayOneShot(Step, 0.8f);
            }
        }

        if (Input.Action("Jump").WasPressedThisFrame && _controller.IsGrounded)
            _source.PlayOneShot(JumpSound);
    }
}
```

### Music that fades between tracks

```csharp
using Mantra.Engine;

// Two flat, looping sources on one GameObject (Group: Music, Play On Start off). Call FadeTo to cross-fade to a track.
public class MusicPlayer : Component
{
    public string FirstTrack { get; set; } = "Music/Explore.ogg";
    public float FadeSeconds { get; set; } = 2f;

    private readonly AudioSource[] _decks = new AudioSource[2];
    private int _current;
    private float _fade = 1f;

    protected override void Awake()
    {
        var sources = new System.Collections.Generic.List<AudioSource>();
        GameObject.GetComponents(sources);
        _decks[0] = sources[0];
        _decks[1] = sources[1];
    }

    protected override void Start() => FadeTo(FirstTrack);

    public void FadeTo(string track)
    {
        _current = 1 - _current;
        AudioSource next = _decks[_current];
        next.Clip = track;
        next.Volume = 0f;
        next.Play();
        _fade = 0f;
    }

    protected override void Update()
    {
        if (_fade >= 1f)
            return;

        _fade = System.MathF.Min(1f, _fade + Time.DeltaTime / FadeSeconds);
        _decks[_current].Volume = _fade;
        _decks[1 - _current].Volume = 1f - _fade;
        if (_fade >= 1f)
            _decks[1 - _current].Stop();
    }
}
```

### A pause menu that keeps its own sounds

<!-- fragment -->
```csharp
Audio.Paused = true;                           // the game's sounds hold; the UI group still plays
Audio.SetGroupVolume(AudioGroup.Music, 0.3f);  // or just turn the music down
```

### An explosion at a point

<!-- fragment -->
```csharp
Audio.PlayClipAt("Sounds/Explosion.wav", transform.Position, 1f);
Destroy(GameObject);   // the sound plays on where it started
```

### A music meter for a game's UI

```csharp
using Mantra.Engine;

// Scales a bar (a UI Image's object) with how loud the music is right now.
public class MusicMeter : Component
{
    public RectTransform? Bar { get; set; }
    public float FullWidth { get; set; } = 200f;

    protected override void Start() => Audio.Metering = true;

    protected override void Update()
    {
        if (Bar is null)
            return;

        // -48 dB and below shows an empty bar, 0 dB a full one.
        float db = Audio.GetLevel(AudioGroup.Music).RmsDecibels;
        float amount = Math.Clamp((db + 48f) / 48f, 0f, 1f);
        Bar.SizeDelta = new System.Numerics.Vector2(FullWidth * amount, Bar.SizeDelta.Y);
    }
}
```
