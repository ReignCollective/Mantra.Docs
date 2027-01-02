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
| [Animator graphs](animator-graphs.md) | Decide what a character plays: states, the transitions between them, and parameters set by scripts. |
| [Blend trees](blend-trees.md) | Mix several clips by parameters: idle, walk and run by speed, or strafing in every direction. |
| [Root motion and animation events](root-motion-and-events.md) | Clips that move the character themselves, and clips that call your scripts at a moment you pick. |
| [Blend shapes](blend-shapes.md) | Other shapes of a mesh, mixed by weight: smiles, blinks, dents. |
| [Sprite animation](sprite-animation.md) | Flipbook clips for 2D: a sprite's frames from a sheet, played by the Animator on its own or in an Animator graph. |
| [Avatars and retargeting](retargeting.md) | Playing a clip made for one character on another with a different skeleton. |
| [Foot Placement](foot-placement.md) | Puts a character's feet on the ground that is there: slopes, stairs and rough terrain. |
| [Limb IK](limb-ik.md) | Puts a hand or foot exactly on a target while the animation plays: both hands on a weapon, a hand on a door handle. |
| [Look At](look-at.md) | Turns a head and eyes, or the whole upper body, to something: people who watch the player, aiming a weapon, turrets. |
| [Chain IK](chain-ik.md) | Bends a tail, tentacle, neck or spine so that its tip reaches something, within limits. |
| [The Mannequin](mannequin.md) | The built-in jointed figure, ready to animate: a stand-in player or crowd. |
| [Materials and textures](materials.md) | What surfaces are made of: lit or unlit, tiling, presets; texture formats (PNG, JPEG, TGA, BMP) and their wrap and filter settings. |
| [Transparent materials](transparency.md) | Glass, holograms and objects that fade out, with refraction and frosted glass. |
| [Custom shaders](custom-shaders.md) | Your own surfaces in a short piece of GLSL, lit like everything else in the scene. |
| [Custom lighting](custom-lighting.md) | A custom shader that lights its surface itself: toon bands, painted ramps, hatching. |
| [Shader graphs](shader-graphs.md) | Custom shaders made from nodes instead of code. |
| [Render textures](render-textures.md) | Textures a camera or a UI canvas draws into: TVs, security monitors, minimaps, computer screens. |
| [Camera](camera.md) | What the player sees: projection, field of view, exposure, screen effects. |
| [Occlusion culling](occlusion-culling.md) | Leaves out what is wholly hidden behind something else before it is drawn. |
| [Auto exposure](auto-exposure.md) | The camera adapting to light like an eye: speeds, amount, metering. |
| [Reflections](reflections.md) | The four ways a camera finds what smooth surfaces reflect, and what each costs. |
| [Decals](decals.md) | Pictures laid over meshes and the terrain inside a box: cracks, stains and road lines, hundreds at once, placed as components or from code. |
| [Light](light.md) | Directional, point and spot lights in physical units, with hard or soft shadows. |
| [Toon shading](toon-shading.md) | A scene lit in flat bands with clean shadow edges instead of realistically. |
| [Ink outlines](ink-outlines.md) | A camera effect that draws ink lines along outlines and creases. |
| [Hull outlines](hull-outlines.md) | A line around every mesh that uses a material, to set characters apart. |
| [Terrain and Terrain Collider](terrain.md) | Large or small ground from a height map: painted layers, holes for caves, generated hills, solid to physics. |
| [Terrain Modifiers](terrain-modifiers.md) | Flatten and paint ground for buildings and roads without changing the saved terrain: Terrain Flatten, or your own. |
| [Big terrains (streaming)](terrain-streaming.md) | Worlds many kilometers wide: only the ground around the players is in memory. |
| [Floating Origin](floating-origin.md) | Keeps positions precise far from the start by moving the world back toward the origin. |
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
| [Acoustics](acoustics.md) | Optional: sound traced through colliders. Walls muffle it by their acoustic material, it comes around corners and through doorways, and rooms echo. |
| [Particle System](particle-system.md) | Fire, smoke, sparks and other effects: emission, shapes, color and size over life, lit or glowing particles. |
| [Water](water.md) | Pools, lakes of any shape, rivers with waterfalls, and oceans, with waves, reflections and currents. |
| [Buoyancy](buoyancy.md) | Makes a Rigidbody float in water: boats, crates, driftwood. |
| [Game UI](ui.md) | Canvas, Canvas Scaler, RectTransform, Image, Text and Canvas Group: menus and HUDs. |
| [Painting UI Images with a shader](ui-image-shaders.md) | A material on an Image: shines, foil cards, ripples and other moving pictures in a UI. |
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
