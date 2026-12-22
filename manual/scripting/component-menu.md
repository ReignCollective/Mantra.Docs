# The Add Component menu

Press **Add Component** at the bottom of the Properties panel to add a component to the selected object. The menu
sorts components into folders:

| Folder | What is in it |
| --- | --- |
| Animation | Motion Path, Path Node |
| Colliders | Box, Sphere, Capsule, Cylinder and Mesh Collider |
| Effects | Particle System |
| Lighting | Light, Probe Volume, Reflection Probe, Interior Volume |
| Physics | Rigidbody, Character Controller, and a Joints folder |
| Rendering | Mesh Renderer, Mesh Text |
| Scripts | Your scripts, unless they choose a folder of their own |
| UI | Button, Canvas, Canvas Scaler, Canvas Group, Dropdown, Image, Rect Mask, Scroll View, Scrollbar, Slider, Text, Text Field, Toggle, Toggle Group, Virtual List |
| UI/Layout | Aspect Ratio Fitter, Content Size Fitter, Grid Layout, Horizontal Layout, Layout Element, Safe Area, Vertical Layout |

Camera sits at the top level, under the folders.

Click a folder to open it, and the row at the top (or Backspace) to go back. Or just start typing: the search box
looks through every folder at once and lists each match with its folder beside it. Up and Down move through the
list, and Enter adds the highlighted component; while searching with nothing highlighted, Enter adds the top match.
Escape closes the menu.

The search matches folder names too, so `physics` lists everything in Physics and its Joints folder, and
`physics hinge` narrows that to Hinge Joint.

## Choosing a folder for a script

A script without any attribute is listed in **Scripts**, under its class name with spaces added: `PlayerController`
shows as "Player Controller". Put `[ComponentMenu]` on the class to list it somewhere else:

```csharp
using Mantra.Engine;

[ComponentMenu("Gameplay/Player Controller")]
public class PlayerController : Component
{
    public float Speed { get; set; } = 5f;
}
```

The text is the folders and then the name shown, separated by `/`. A folder that does not exist yet is made for it,
and a folder that does exist (such as Physics) is shared with the built-in components.

| Attribute | Where the script appears |
| --- | --- |
| *(none)* | Scripts > class name with spaces |
| `[ComponentMenu("Gameplay/Player Controller")]` | Gameplay > Player Controller |
| `[ComponentMenu("Enemies/Flying/Bat")]` | Enemies > Flying > Bat (folders can nest) |
| `[ComponentMenu("Gameplay/")]` | Gameplay > class name with spaces (a `/` at the end keeps the usual name) |
| `[ComponentMenu("Spinner")]` | Spinner, at the top level |
| `[ComponentMenu(Hidden = true)]` | Not in the menu |

A hidden component can still be added from code with `AddComponent`, or by dragging its script onto an object. Hide
the helpers that only make sense when another script adds them:

```csharp
using Mantra.Engine;

// Added by Spawner when it creates an enemy; never by hand.
[ComponentMenu(Hidden = true)]
public class SpawnedMarker : Component
{
    public int Wave { get; set; }
}
```

The attribute only changes the menu. It changes nothing about how the script is saved, and renaming a folder in it
does not affect scenes that already use the script.
