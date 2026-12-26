# Level of detail (LOD Group)

A detailed model costs the same to draw whether it fills the screen or is a few pixels across. **Levels of detail**
(LODs) fix that: cheaper versions of an object are drawn in its place as it gets smaller on screen, and far enough
away it can stop being drawn at all. A field of 600 detailed boulders draws about 7 times fewer triangles with three
levels each, and looks the same.

Mantra has two ways to give objects levels, and both pick them the same way:

- **Meshes that carry their own levels.** A model's mesh can have cheaper versions of itself: ones you made in your
  modeling program (named `_LOD0`, `_LOD1`...), or ones Mantra makes when you tick **Generate LODs** in the model's
  import settings. Every Mesh Renderer that draws that mesh switches by itself. Nothing to set up on the object.
- **The LOD Group component.** Holds a list of levels, each an object with any meshes and materials under it. Use it
  when a far version is a different object, not only fewer triangles: a house whose far level is one box, a tree whose
  far level is a [card](#cards), a character whose far level leaves out its gear.

[Painted foliage](foliage.md#levels-of-detail) uses both, so a forest of trees with levels costs a fraction of one
without.

## How a level is picked

Each level has a **screen size**: the least share of the view's height, in percent, the object must cover for that
level to be drawn. Level 0 (full detail) is drawn while the object covers at least its size, level 1 while it covers
at least the next size, and so on. Below the last level's size the object is not drawn. A last size of 0 draws the last
level however small.

Because it is measured on screen, not in meters, zooming in (a scope, binoculars, a narrow field of view) shows full
detail far away, and a wide field of view switches sooner. Orthographic cameras measure against their size.

Each view picks its own levels: the Game view, the Scene view and every [render texture](render-textures.md) camera.
A level switches back only once the size has moved 10% past its threshold, so an object sitting on a boundary doesn't
flicker. Switches **dissolve** over a fifth of a second: both levels are drawn for a moment, each keeping the pixels
the other leaves out. With TAA the dissolve is smooth.

Shadows use the level the camera draws, and the sun's far shadow cascades use one level cheaper (shadows there are
small and soft anyway). The game-wide **Skip Shadow LOD Levels** makes every cascade cheaper still. Light bakes always
use level 0. [Ray-traced reflections](reflections.md) see the level each
object is switching to.

## LOD Group

Add one with **Add Component > Rendering > LOD Group** on the object above the levels. The simplest set-up is a
parent with one child per level:

```
Rock            (LOD Group)
  LOD0          (the detailed mesh)
  LOD1          (fewer triangles)
  LOD2          (fewer still)
```

With **Levels** left empty, the group's own children are its levels, in order. Mesh renderers under the group that
belong to no level are always drawn. Each level can be a whole hierarchy of objects with many renderers; only the
level being drawn is drawn, but scripts still see every renderer as enabled.

| Property | Default | Description |
| --- | --- | --- |
| **Levels** | empty (the children) | The level objects, most detailed first. |
| **Screen Sizes** | 25, 10, 3, 1, 0.5, 0.25 | For each level, the least share of the view's height, in percent, the group must cover for that level to be drawn. Each should be smaller than the one before. Levels without a size use the defaults, and a last level without a size is never culled. |
| **Bias** | 1 | Scales this group's sizes. 2 keeps each level until the object is half as big on screen; 0.5 switches sooner. |
| **Force Level** | -1 | Always draw this level (0 is the most detailed). -1 picks by size. Handy to check how a level looks up close. |
| **Fade Time** | 0.2 | Seconds a switch takes. 0 switches at once. |
| **Shadow LOD Offset** | 1 | How many levels cheaper the shadow is in the sun's far cascades. 0: the same level as drawn. Near shadows always use the drawn level. |

### The LOD bar

At the top of a LOD Group in Properties, a bar shows each level as a colored segment, as wide as the range of sizes it
is drawn at (biggest on the left), with the size where it hands over to the next. A dark **Culled** segment shows where
the object stops being drawn. **Drag a divider** to change where one level gives way to the next; each drag is one
undo step. The pointer turns into a resize arrow over a divider.

A white line shows how big the group is in the Scene view right now, and the level the Scene view draws is outlined.
The line under the bar says it in words, such as "Scene view: LOD 1 at 5.61% of the view's height". Move the Scene
view's camera toward and away from the object to watch the levels change.

### Previewing distances

Under the bar is a thin **preview strip** on the same scale, with a tick where each level hands over to the next.
**Drag along the strip** to see the object at that size on screen: the Scene view moves out (or in) to the distance
where the object is that big, looking the same way it did. A square is drawn over the view, centered on the object
and as tall as that share of the view's height: that is what the size measures (a ball just around the object, as
seen on screen). It is in the color of the level drawn, with the size and level written above it, such as "12%: LOD 2"
(or "0.4%: Culled"). Watch the levels swap as the square crosses each level's size. Let go and the Scene view goes back to where it was.

The preview only moves the view: it never changes the levels or their sizes, so it is safe to drag freely. The strip is
kept apart from the bar so a preview can't move a divider by accident. An orthographic Scene view previews in
perspective, since size on screen depends on distance.

### Generate Levels

A group with only one level shows a **Generate Levels** button. It turns on **Generate LODs** in the import settings
of the models that level draws, then adds LOD1, LOD2... after it: copies of level 0 in which every mesh draws its
cheaper version. The sizes come from the model's import settings. One undo step takes it all back, the import
setting included. When nothing can be made (built-in meshes, meshes under 500 triangles), the status
bar says why.

## Meshes with levels

### Hand-made levels in an FBX

Name your meshes with `_LOD` and a number in your modeling program: `Rock_LOD0`, `Rock_LOD1`, `Rock_LOD2`. When the
model is imported, the higher numbers become levels of the `_LOD0` mesh, and anything that draws `Rock_LOD0` switches
by itself. Level 0 should come first, and every level should keep the same pivot.

### Generated levels

Tick **Generate LODs** in a model's import settings (select the `.fbx` in the Assets panel) and Mantra makes cheaper
versions of every mesh when it imports it, each with about half the triangles of the one before, keeping the shape's
outline, its UV seams and its hard edges. A mesh lit flat (hard edges everywhere) can't lose triangles this way. It is off by default, so models import exactly as exported.

| Setting | Default | Description |
| --- | --- | --- |
| **Generate LODs** | off | Makes cheaper versions of every mesh. Meshes with hand-made levels and meshes under 500 triangles are left alone. |
| **LOD Levels** | 3 | How many cheaper versions to make, 1 to 4 (fewer when a mesh can't lose more triangles without changing shape). |
| **LOD 0 Size (%)**, **LOD 1 Size (%)**... | 25, 10, 3, 1 | The screen size of each level, for generated and hand-made levels alike. |
| **Cull Below (%)** | 0 | Below this share of the view's height the mesh is not drawn. 0 draws the last level however small. |

**Model Info** lists each mesh that has levels with every level's triangles, and its **Preview Level** dropdown shows
one level in the preview, as it looks far away.

A Mesh Renderer that draws a mesh with levels shows two more settings: **LOD Bias** (as a group's Bias) and **Force
LOD Level** (as a group's Force Level). [Skinned Mesh Renderers](skinned-mesh-renderer.md)
show them too.

### Characters

**Generate LODs** works for meshes bent by bones and meshes with [blend shapes](blend-shapes.md) too. Every level keeps its
bones, weights and shapes, so a character far away moves and talks as it does up close, and only the level being drawn is
bent. Places that bend apart, such as lips and eyelids, stay apart in every level.

Hair made of cards (many small separate strips) keeps its triangles: a strip is all outline, so there is nothing to
take away without changing its shape. For hair that costs too much far away, make a simpler one in your modeling program
and name the two `Hair_LOD0` and `Hair_LOD1`.

## Levels inside levels

A prefab with a LOD Group of its own, or a mesh with levels of its own, can sit in a level of a bigger LOD Group. Both
choices apply: the bigger group picks whether its level is drawn at all, and what is in that level picks its own detail
by its own size on screen.

```
House               (LOD Group)
  Near
    Walls
    Chair           (a prefab with its own LOD Group: LOD0, LOD1)
    Table           (a mesh with levels)
  Far               (a simple block)
```

While the house draws **Near**, the chair and the table each switch by themselves as you walk away from them. Once the
house draws **Far**, neither is drawn, whatever level it is at, and neither casts a shadow. While the house dissolves
from one level to the other, everything in the two dissolves with it. The house's size on screen is measured around
everything in its levels.

To keep a mesh at full detail in there, set its **Force LOD Level** to 0.

## Cards

A **card** is a picture of an object, taken from many directions, drawn on one flat square that turns to face the
camera. Far away it looks like the real thing, lit by the scene's lights and casting a shadow of the right shape,
for two triangles. It is the last level for trees, bushes and props seen across a big world.

To make one, select a LOD Group and press **Bake Card Level**. Mantra takes pictures of level 0 from 64 directions
over its upper half, color and surface direction (so the card is lit like the object), and adds a last level, "LOD
Card", that draws them. The files go to `Assets/Cards`:

| File | What it is |
| --- | --- |
| `<name> Card Color.png` | The object's color from each direction, with see-through edges. |
| `<name> Card Normals.png` | Which way the surface faces in each picture, so lights and shadows fall on the card as on the object. |
| `<name> Card.mat` | The card's material, using the built-in **Card Shader**. |

After changing the object, press **Bake Card Again**: the pictures are taken again and the material keeps its
settings. The group's sizes get a slot for the card; drag its divider in the LOD bar to choose where the card takes
over.

The **Card Shader** blends the four pictures nearest the direction the card is seen from, so it turns smoothly as the
camera moves around it. Its settings:

| Setting | Default | Description |
| --- | --- | --- |
| **Tint** | white | Multiplies the card's color, to match it to the object under different light. |
| **Roughness** | 0.85 | How shiny the card is. |
| **Shadow Offset** | 0.5 | How far the card's shadow is pushed back from the light, in the object's radius, so the card doesn't shade itself. |

Cards are seen from above and from the side, not from below. They don't show in ray-traced reflections or cast
ray-traced shadows: there the level before the card is used.

## Seeing levels in the Scene view

Pick **LOD Levels** in the Scene view's [draw mode](../editor/draw-modes.md) dropdown: every object is drawn in the
color of the level it draws (green full detail, then yellow, orange, red, magenta, blue, cyan) and objects without
levels in grey. The LOD bar uses the same colors. **Debug > New LOD Test** opens a built-in scene of 3,000 boulders,
each a LOD Group with three levels, to try it on.

## Settings for the whole game

**Settings > Graphics > Level of Detail** has settings that apply to every LOD Group and every mesh with levels:

| Setting | Default | Description |
| --- | --- | --- |
| **LOD Bias** | 1 | Scales how big objects count as on screen. Above 1 keeps detailed levels further away (2: until objects are half as big). Below 1 switches to cheaper levels sooner. |
| **Skip LOD Levels** | 0 | Draws everything this many levels cheaper than its size asks for (never past its last level). 1 or 2 for low settings. |
| **Skip Shadow LOD Levels** | 0 | Casts shadows this many levels cheaper than what is drawn, in every sun cascade (on top of each group's **Shadow LOD Offset** in the far ones, never past the last level). What the camera draws doesn't change. 1 for low settings. Painted [foliage](foliage.md#shadows) follows it too. |

Each [Camera](camera.md) has its own **LOD Bias** too, multiplied with the game's.

## Scripting

```csharp
using Mantra.Engine;

// An options menu's detail setting: Low, Medium or High.
public static class DetailSetting
{
    public static void Apply(int level)
    {
        Graphics.LodBias = level switch { 0 => 0.6f, 1 => 1f, _ => 1.5f };
        Graphics.LodSkipLevels = level == 0 ? 1 : 0;
        Graphics.ShadowLodSkipLevels = level == 2 ? 0 : 1;
    }
}
```

| Member | Description |
| --- | --- |
| `Graphics.LodBias`, `Graphics.LodSkipLevels`, `Graphics.ShadowLodSkipLevels` | The game-wide settings above. |
| `Camera.LodBias` | The camera's own bias. |
| `LodGroup.Levels`, `ScreenSizes`, `Bias`, `ForceLevel`, `FadeTime`, `ShadowLodOffset` | The group's settings. |
| `LodGroup.CurrentLevels` | The level objects in use: `Levels`, or the children when it is empty. |
| `MeshRenderer.LodBias`, `MeshRenderer.ForceLodLevel`, `MeshRenderer.LodLevelCount` | A mesh's own levels on this renderer. |
| `MeshData.SetLods(levels, screenSizes)` | Gives a mesh made in code its levels: other `MeshData`s, and optionally one size per level (this mesh first). |
| `MeshData.GenerateLods(levels)` | Makes the levels for a mesh made in code, each with about half the triangles of the one before. |
| `Cards.Bake(renderer, source, folder, name)` | Bakes a card of an object (its LOD Group's level 0) into a folder: the two pictures and the material. |
| `Cards.AddCardLevel(group, card)` | Adds a baked card as the group's last level (or updates the card level it already has). |

```csharp
using System.Numerics;
using Mantra.Engine;

// A bumpy mound made in code (8,192 triangles), with up to three cheaper versions made for it.
public class Mound : Component
{
    protected override void Start()
    {
        const int cells = 64;
        const float size = 8f;
        var corners = new Vector3[(cells + 1) * (cells + 1)];
        for (int z = 0; z <= cells; z++)
        {
            for (int x = 0; x <= cells; x++)
            {
                float u = x / (float)cells - 0.5f, v = z / (float)cells - 0.5f;
                float height = MathF.Max(0f, 1f - 4f * (u * u + v * v)) * (1.5f + 0.2f * MathF.Sin(x * 0.7f) * MathF.Cos(z * 0.5f));
                corners[z * (cells + 1) + x] = new Vector3(u * size, height, v * size);
            }
        }

        var triangles = new int[cells * cells * 6];
        for (int z = 0, t = 0; z < cells; z++)
        {
            for (int x = 0; x < cells; x++, t += 6)
            {
                int a = z * (cells + 1) + x, b = a + 1, c = a + cells + 1, d = c + 1;
                (triangles[t], triangles[t + 1], triangles[t + 2]) = (a, c, b);
                (triangles[t + 3], triangles[t + 4], triangles[t + 5]) = (b, c, d);
            }
        }

        var mound = new MeshData("Mound");
        mound.SetTriangles(corners, triangles, normals: SmoothNormals(corners, triangles));
        mound.GenerateLods(levels: 3);

        (GameObject.GetComponent<MeshRenderer>() ?? GameObject.AddComponent<MeshRenderer>()).Mesh = mound.Handle;
    }

    // Smooth normals, so the levels can merge corners (a mesh lit flat can't lose triangles).
    private static Vector3[] SmoothNormals(Vector3[] corners, int[] triangles)
    {
        var normals = new Vector3[corners.Length];
        for (int t = 0; t < triangles.Length; t += 3)
        {
            Vector3 n = Vector3.Cross(corners[triangles[t + 1]] - corners[triangles[t]], corners[triangles[t + 2]] - corners[triangles[t]]);
            normals[triangles[t]] += n;
            normals[triangles[t + 1]] += n;
            normals[triangles[t + 2]] += n;
        }

        for (int i = 0; i < normals.Length; i++)
            normals[i] = Vector3.Normalize(normals[i]);
        return normals;
    }
}
```

### For tools and plugins

A tool that makes objects with levels (a tree generator, say) can build the levels as child objects under a LOD Group,
then bake the card with `Cards.Bake` and add it with `Cards.AddCardLevel`. A plugin in the editor bakes it with
`Editor.BakeCard` (or `Cards.Bake` inside `Editor.RunWithRenderer`), with no button for the user to press: see
[Writing a plugin](../scripting/writing-plugins.md#the-editor-part). Keep every level's pivot and height the
same, so wind and painting treat them alike. A tool can also bring its own pictures: a card level is a child object
drawing the built-in `BuiltinMeshes.Card` mesh with a material that uses the Card Shader, its **Color Atlas** and
**Normal Atlas** set to the pictures (8 x 8 directions over the upper half of a sphere around the object).

## Tips

- Level 0 should be the only level with fine detail: halving the triangles at each level is a good rule.
- Keep levels the same size and pivot, or the switch shows as a jump.
- Don't go too cheap too early: 25%, 10% and 3% of the view's height are good starting sizes for props.
- Check a scene in the [profiler](../editor/profiler-files.md) before and after: the prepass and shadow triangle counts
  show what levels save.
