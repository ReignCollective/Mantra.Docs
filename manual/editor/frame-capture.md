# Frame Capture

Frame Capture saves pictures of your game while it plays: ten a second, for example, for as long as you like. Use it to
look at a movement picture by picture, to catch something that is gone after three frames, or to check a build with
nobody watching. The game keeps playing at its own speed meanwhile.

For one picture of the Game view, see [Game view screenshots](screenshots.md).

## In the Editor

Press Play, then choose **Debug > Start Frame Capture**. **Debug > Stop Frame Capture** ends it, and so does leaving
Play Mode. The status bar shows how many pictures were saved and where. **Debug > Open Captures Folder** opens the
folder, which is next to **Assets**. The capture goes on when the **Game** tab is behind another tab.

This uses the default settings. A script or the command line can change them.

## What it saves

Each capture gets a folder of its own, named after the scene (or the name you give) and the time it started:

| File | What it is |
| --- | --- |
| `frame-000001.jpg`, ... | The pictures: 360 pixels high and in the game's shape by default. They show exactly what the player sees, the game's UI included. |
| `sheet-001.jpg`, ... | Contact sheets: sixteen pictures side by side, each with its number, its time and the latest mark. |
| `frames.json` | When each picture is from, the settings, the marks, and any pictures that were skipped. |

Each line of `frames` in `frames.json` is one picture:

| Name | What it says |
| --- | --- |
| `file` | The picture's file. |
| `time` | The game's time in the picture, as `Time.ElapsedTime` gives it. |
| `realTime` | Real seconds since the capture started. |
| `frame`, `fixedStep` | The number of the drawn frame, and how many physics steps had run. |
| `sinceLast` | Seconds of game time since the picture before. |
| `sheet`, `row`, `column` | Its place on a contact sheet, counted from 1. |
| `mark` | The latest mark, if there was one. |

A picture is the first frame drawn at or after its moment, and its time is the time it really shows. If saving can't
keep up, a picture is skipped and listed under `dropped`. The game never waits for one, unless you ask for a
[fixed step](#a-fixed-step).

## From a script

```csharp
using Mantra.Engine;

public class KneelCapture : Component
{
    protected override async void Start()
    {
        FrameCapture capture = FrameCapture.Start(new FrameCaptureSettings { Name = "Crouch to kneel", Rate = 10 });
        await Wait.Seconds(1f);

        capture.Mark("kneel");
        await Wait.Seconds(3f);

        FrameCaptureResult result = await capture.StopAsync();
        Debug.Log($"{result.FramesSaved} pictures in {result.Folder}");
    }
}
```

`StopAsync` is done once every file is written. `result.Error` says what went wrong, if anything did.
`result.DeleteFrames()` deletes the single pictures and keeps the sheets, and `result.Delete()` deletes the whole
capture. Several captures can run at once.

The settings:

| Setting | Default | What it does |
| --- | --- | --- |
| `Name` | the scene's name | What the capture's folder is called, before the time. |
| `Folder` | Captures | Where that folder goes. Captures is next to Assets in the Editor, and in `Application.UserDataFolder` in a game. |
| `Rate` | 10 | Pictures per second of game time. 0 saves every drawn frame. |
| `Timing` | `RealTime` | See [a fixed step](#a-fixed-step). |
| `Duration` | none | Stop after this many seconds of game time. |
| `MaxHeight` | 360 | The pictures' height. 0 is the game's own size. |
| `Camera` | none | Save what this camera sees instead of the player's view. |
| `IncludeUI` | true | Whether the game's UI is in the pictures. |
| `Format`, `Quality` | `Jpeg`, 85 | `Png` keeps every pixel exactly, in files several times bigger. |
| `ContactSheet` | true | Whether to make contact sheets. |
| `PicturesPerSheet`, `SheetColumns`, `SheetPictureHeight` | 16, 4, 270 | How the sheets are laid out. |
| `SheetCrop` | all of it | The part of the picture the sheets show, as shares of its width and height: left, top, width, height. |
| `KeepFrames` | true | False saves only the sheets and the times. |
| `MaxBytes`, `WhenFull` | 500 MB, `Stop` | See [disk space](#disk-space). |
| `MaxFolderBytes` | 2 GB | See [disk space](#disk-space). |

A second camera shows a movement from the side, whatever the player's camera does. The scene is drawn once more for each
of its pictures, so it costs more than the player's view.

```csharp
using System.Numerics;
using Mantra.Engine;

public class SideView : Component
{
    public Camera? Side { get; set; }

    protected override void Start()
    {
        FrameCapture.Start(new FrameCaptureSettings
        {
            Name = "Side",
            Camera = Side,
            KeepFrames = false,                                   // only the sheets
            SheetCrop = new Vector4(0.3f, 0.1f, 0.4f, 0.8f),      // the middle, where the character is
        });
    }
}
```

A new camera's exposure is automatic. If the side view is much darker or brighter than the game, give it the same exposure
settings as the player's camera.

`FrameCapture.TakeScreenshot` saves one picture at the game's full size:

```csharp
using Mantra.Engine;

public class PhotoMode : Component
{
    public async void TakePhoto()
    {
        string? file = await FrameCapture.TakeScreenshot("photo.png");
        Debug.Log(file is null ? "The photo could not be saved." : $"Saved {file}");
    }
}
```

## From the command line

These options work with a built game, and with `Mantra.Player --project` for a project that isn't built:

```
Mantra.Player --project MyGame --capture shots --capture-after 3s --capture-for 20s --quit-after 30s
Mantra.Player --project MyGame --screenshot shot.png --capture-after 3s --quit-after 5s
```

| Option | What it does |
| --- | --- |
| `--capture <folder>` | Save a capture in a folder of its own in this one. |
| `--capture-name <name>` | Name it. |
| `--capture-rate 10` | Pictures a second, or `all` for every drawn frame. |
| `--capture-height 360` | The pictures' height, or 0 for the game's own size. |
| `--capture-after 3s` | Wait first: seconds (`3s`) or drawn frames (`90`). |
| `--capture-for 20s` | Then stop, after seconds or drawn frames. Without it, the capture ends when the game quits. |
| `--capture-step fixed` | See [a fixed step](#a-fixed-step). |
| `--capture-limit 500MB` | The most this capture may take. 0 is no limit. |
| `--capture-folder-limit 2GB` | The most all captures in the folder may take. 0 is no limit. |
| `--capture-sheets-only` | Save only the contact sheets and the times. |
| `--screenshot <file>` | Save one picture at the game's full size. It uses `--capture-after` too. |

The game goes on after the capture, so add `--quit-after` when nobody is there to close it. While it captures, the game
also runs when its window is behind others. A minimized window draws nothing, so nothing is saved. With `--headless` there
are no pictures at all, and the log says so.

## A fixed step

On a slow computer the game draws few frames, so a movement comes out in jumps. With a fixed step
(`Timing = FrameCaptureTiming.FixedStep`, or `--capture-step fixed`), every drawn frame moves the game on by exactly
1 / Rate seconds and is saved, however long that takes. Nothing is skipped. Even a computer with no graphics card saves
smooth movement, though it takes longer than the movement does.

It also makes two runs comparable: from the command line the game takes these steps from its first frame, so the same
scene gives the same times and the same poses every time. That holds as long as the game itself does the same thing each
time, with no player input or unseeded random numbers.

- The game looks too slow or too fast while it is captured, and its sound doesn't match.
- Physics keeps its own step.
- `--capture-after`, `--capture-for` and `--quit-after` count the game's seconds, not real ones.
- With a Rate of 0 (`all`), the game takes 60 steps a second.
- It works offline and for a player who hosts the game. A game connected to another program's server can't use it, because
  that server's clock doesn't wait. The log says so, and nothing is captured.

## Disk space

A capture stops when its files reach **500 MB**. With `WhenFull = FrameCaptureWhenFull.DeleteOldestFrames` it goes on
and deletes its own oldest pictures instead, keeping the sheets.

All captures in the same folder may take **2 GB** together. After that the oldest are deleted to make room for new
ones. Move a capture somewhere else to keep it for good. Change the limit in **Settings > Editor > Frame Captures > Folder
Limit**, with `MaxFolderBytes`, or with `--capture-folder-limit`. Only files that a capture wrote are ever deleted, so
anything else in the folder is safe.

If the disk is full or the folder can't be written to, the capture stops with an error in the Console and the game plays
on.
