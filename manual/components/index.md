# Components

Every built-in component, with all of its properties and working examples. Each page lists:

- what the component does, and the rules it follows;
- its **properties**: name, type, default and meaning, exactly as a script sees them (the inspector shows the same
  names with spaces: `FieldOfViewDegrees` is **Field Of View Degrees**);
- its **methods**, and the run-time values that only mean something while playing;
- **examples**: complete scripts you can drop into a project.

| Component | What it does |
| --- | --- |
| [Transform](transform.md) | Position, rotation, scale, and the parent/child hierarchy. Every GameObject has one. |
| [Mesh Renderer](mesh-renderer.md) | Draws a mesh (built-in or from an FBX model) with a material. |
| [Skinned Mesh Renderer](skinned-mesh-renderer.md) | Draws a mesh that bends with a skeleton of bone objects (rigged FBX models). |
| [LOD Group](level-of-detail.md) | Draws cheaper versions of an object as it gets smaller on screen: hand-made levels, generated ones, and baked cards. |
| [Sprite Renderer](sprite-renderer.md) | Draws a picture on a flat rectangle: the building block of 2D games. Pixels per unit, pivot, flips, sorting, built-in shapes, sprites from a sprite sheet. |
| [Tilemap](tilemap.md) | A grid of tiles from sprite sheets: the ground and walls of a 2D level. Painted with the Tile Palette's brushes (paint, erase, box, fill, pick, stamps), or from scripts; rule tiles pick their sprites from their neighbours. |
| [Animator](animator.md) | Plays animation clips (from FBX animations, as `.anim` files) on a model, and crossfades between them. |
| [Sprite animation](sprite-animation.md) | Flipbook clips for 2D: a sprite's frames from a sheet, played by the Animator on its own or in an Animator graph. |
| [Materials and textures](materials.md) | What surfaces are made of: lit or unlit, tiling, presets; texture formats (PNG, JPEG, TGA, BMP) and their wrap and filter settings. |
| [Camera](camera.md) | What the player sees: projection, field of view, exposure, screen effects. |
| [Auto exposure](auto-exposure.md) | The camera adapting to light like an eye: speeds, amount, metering. |
| [Decals](decals.md) | Pictures laid over meshes and the terrain inside a box: cracks, stains and road lines, hundreds at once, placed as components or from code. |
| [Light](light.md) | Directional, point and spot lights in physical units, with hard or soft shadows. |
| [Terrain and Terrain Collider](terrain.md) | Large or small ground from a height map: painted layers, holes for caves, generated hills, solid to physics. |
| [Terrain Modifiers](terrain-modifiers.md) | Flatten and paint ground for buildings and roads without changing the saved terrain: Terrain Flatten, or your own. |
| [Foliage](foliage.md) | Grass and trees painted onto a terrain, drawn by the GPU: wind, light through the blades, built-in plants. |
| [Rigidbody](rigidbody.md) | Makes an object a physics body: dynamic or kinematic. |
| [Colliders](colliders.md) | Box, Sphere, Capsule, Cylinder and Mesh colliders, triggers and physics materials. |
| [Character Controller](character-controller.md) | Walks a player or creature: slopes, steps, platforms, jumping. |
| [Joints](joints.md) | Fixed, Ball, Hinge, Slider and Distance joints between Rigidbodies. |
| [Motion Path](motion-path.md) | Moves an object along a smooth path of nodes; camera fly-throughs. Includes Path Node. |
| [Spline](spline.md) | Smooth curves through points drawn in the Scene view, with a width, depth and speed at each point: rivers, roads, fences. |
| [Spline Mesh](spline-mesh.md) | A road, curb, wall or your own cross-section swept along a spline, or a mesh repeated and bent along it: fences, guardrails. |
| [Probe Volume and Reflection Probe](probes.md) | Baked bounce light and reflections. |
| [Interior Volume](interior-volume.md) | Dark rooms in buildings, those made at run time too, without baking. |
| [Audio Source and Audio Listener](audio.md) | Sound: clips (WAV, Ogg, MP3), positioned and flat sources, mixer groups, the listener. |
| [Acoustics](acoustics.md) | Optional: sound traced through colliders, muffled behind walls by each collider's acoustic material. |
| [Particle System](particle-system.md) | Fire, smoke, sparks and other effects: emission, shapes, color and size over life, lit or glowing particles. |
| [Game UI](ui.md) | Canvas, Canvas Scaler, RectTransform, Image, Text and Canvas Group: menus and HUDs. |
| [UI controls and events](ui-controls.md) | Button, Toggle, Toggle Group, Slider, Progress Bar, On Click lists, and pointer events for your own components. |
| [UI layout](ui-layout.md) | Horizontal, Vertical and Grid Layout, Layout Element, Content Size Fitter, Aspect Ratio Fitter and Safe Area. |
| [UI scrolling](ui-scrolling.md) | Scroll View, Scrollbar, Rect Mask, and Virtual List for very long lists. |
| [UI text input](ui-text-input.md) | Text Field for typing names and messages, and Dropdown for choosing from a list. |
| [UI navigation](ui-navigation.md) | Using menus with the keyboard and gamepad: moving the selection, Submit and Cancel. |
| [UI in the 3D world](ui-world.md) | Camera and World canvases: signs, screens and name tags in the scene, clickable through the camera. |
| [Menus and screens](ui-menus.md) | Menu Screens for main menus, settings and pause menus with Back, and the ready-made sample menus. |
| [Mesh Text](mesh-text.md) | Text in the world on any object, sharp at any distance: signs, labels, 2D games. |
| [Fonts](fonts.md) | Font files (.ttf, .otf, collections), their import settings, and the font cache. |

Your own scripts are components too: see [Scripting](../scripting/index.md).

## Adding a component

In the editor, select an object and press **Add Component** in the Properties panel. Components are sorted into
folders (Colliders, Lighting, Physics and so on), and you can type to search them all: see
[The Add Component menu](../scripting/component-menu.md). From a script:

<!-- fragment -->
```csharp
Light light = gameObject.AddComponent<Light>();
light.Type = LightType.Point;
```

Right click in the Hierarchy for ready-made objects: **Create 3D Object** (Cube, Sphere, Floor, [Mannequin](mannequin.md), Terrain, [Decal](decals.md)), **Create Camera**,
**Create Lighting** (Directional Light, Point Light, Spot Light, Light Probe Volume, Reflection Probe), **Create UI** (Canvas, Panel, Image, Text, Button, Toggle, Toggle Group, Slider, Progress Bar), **Create Motion Path** and **Create Spline**. For anything else, **Create Empty** and add the
components. Right-clicking an object makes the new one its child; right-clicking the empty space below the
objects puts it at the top level. The **New** button at the left of the Hierarchy's toolbar opens the same Create
items and always puts the new object at the top level, for when the list is too full to leave empty space to click.

## Changing the order

Components are listed in the Properties panel in the order they are on the object, and that order is saved with the
scene. To change it, open a component's **⋮** menu and choose **Move Up** or **Move Down**, or drag the component's
title above or below another one; a line shows where it will go. **Ctrl+Z** puts it back.

The Transform (or RectTransform, on UI objects) is always first and never moves. On a prefab copy, the components
that come from the prefab keep the prefab's order; components you added to the copy can be reordered among
themselves. To reorder the prefab's own components, open the prefab.

From a script, `MoveComponent` takes the new position (1 is right after the Transform):

<!-- fragment -->
```csharp
Light light = gameObject.GetComponent<Light>()!;
gameObject.MoveComponent(light, 1);   // now the first component after the Transform
```
