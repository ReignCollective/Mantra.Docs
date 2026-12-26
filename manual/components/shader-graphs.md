# Shader graphs

A **shader graph** is a [custom shader](custom-shaders.md) made from nodes instead of code. Link a few nodes (a
color, the time, a sine, a mix) into the **Surface Output** node, and the surface looks that way, lit by every light,
shadow, baked light, reflection and fog in the scene, exactly as a shader written in code is.

A shader graph is a `.shadergraph` file. Mantra turns it into the same GLSL a `.shader` file holds, so everything a
custom shader does, a graph does too: a [material](materials.md) picks it in its **Shader** field and shows its
fields, it draws opaque, Masked and Transparent materials, it changes while the game runs as you edit it, it shows in
ray-traced reflections and light bakes, and game builds ship it compiled. A graph can even light its surface its own
way, for toon and comic book looks: see [Lighting the surface yourself](#lighting-the-surface-yourself).

## Making one

1. In the Assets panel, right-click a folder and pick **Create > Shader Graph**. It opens in the
   [Graph panel](../editor/graph-panel.md) with a starter graph: a **Color** and a **Roughness** parameter linked
   into the Surface Output node.
2. Select the file in the Assets panel and click **Create Material** in Properties to make a material that uses it.
   Drag the material onto an object.
3. Add nodes with Space (or right-click > **Add Node...**) and link them into the Surface Output node.

Every change to the graph compiles again in the background, and every object using it changes within a fraction of a
second, in every view. The Graph panel's toolbar shows how costly the shader is ("about 120 operations a pixel"); see
[How costly is a shader?](custom-shaders.md#how-costly-is-a-shader).

## Built-in sample graphs

Seven sample graphs and five subgraphs ship with the engine, in the Assets panel's **Built-in > Shader Graphs**
folder. Pick a graph in a material's **Shader** field like any shader, or select it and click **Make an Editable
Copy** to see how it is made: the copy goes to `Assets/Shaders` and opens in the Graph panel. The test scene
`shaders` (Debug > New Shaders Test) shows the graphs in a row in front of the built-in shaders, the Toon Graph and
Comic Graph on the first plinth.

| Graph | What it shows |
| --- | --- |
| Rust Graph | The built-in Rust Shader made as a graph, node for node: patches of rust from the **Rust Mask** subgraph, with finer noise for the rust's shade and roughness. It draws the same as the shader and costs about the same. |
| Dissolve Graph | The Dissolve Shader as a graph: metal burning away in a noise pattern, with a glowing edge (use it on a Masked material). |
| Hologram Graph | A glowing hologram: the **Scrolling Lines** subgraph and a Fresnel rim. |
| Waving Flag Graph | A flag that waves in the wind: a **Vertex Offset** that grows from the pole, and stripes from a Custom Function node written in GLSL. Use it on a mesh with many vertices; a cube has too few to bend. |
| Force Field Graph | A see-through bubble (use it on a Transparent material) that glows at its rim and where it meets other surfaces (Depth Fade), with a pulse running over it. |
| Toon Graph | The built-in Toon Shader made as a graph: it lights itself with a **Light Output** fed by the **Toon Lighting** subgraph (flat bands with a tinted shade, a sharp highlight, a rim, or a painted ramp) and an **Indirect Output** (mostly flat ambient light). It draws the same as the shader. |
| Comic Graph | The built-in Comic Shader made as a graph: Toon Lighting in one band with no rim, and the **Comic Ink** subgraph's pen hatching (or halftone dots) over the main sun's shade and over the ambient light. It draws the same as the shader. |

| Subgraph | Inputs | Output |
| --- | --- | --- |
| Rust Mask | Position, Amount, Scale, Mask Texture, UV | Rust: 1 where the surface has rusted, 0 where it is bare. With a Mask Texture, its red channel says where (white rusts first); without one, fractal noise in the position. |
| Moss on Top | Color, Moss Color, Amount, Normal | Result: the base color with moss on the faces that point up; Moss Mask: how much moss. |
| Scrolling Lines | Position, Lines per Meter, Speed | Lines: thin bright lines across the world that move up over time. |
| Toon Lighting | Bands, Softness, Shade Color, Shade Amount, Ramp, Highlight, Highlight Size, Rim Width, Rim Strength | Light: what one light adds in toon bands, for a Light Output. The sun and moon leave Shade Amount of their light, tinted by Shade Color, in their shade; a lamp lights nothing on its far side. With a Ramp texture, its colors replace the bands. Set the inputs on the node, or link parameters into them. |
| Comic Ink | N dot L, Shadow, Softness, Ink Color, Strength, Density, Spacing, Dots | Ink: hatching lines (or dots) over a light's shade, as a color to multiply with: white where there is no ink. Feed it N dot L and Shadow in a Light Output's chain, or the Main Sun node's in an Indirect Output's. |

A Subgraph node's file field lists the built-in subgraphs too, so any graph can use them. A copy of a
built-in graph keeps using the built-in subgraphs it names; copy a subgraph too to change it.

## Walkthrough: rusty metal

This builds a small version of the Rust Graph, to show how the parts fit together.

1. Right-click a folder in the Assets panel and pick **Create > Shader Graph**. Name it "My Rust".
2. With nothing selected in the graph, Properties shows its parameters. Rename the starter **Color** to
   "Metal Color" and make it light grey. Add three more, all exposed: a Color "Rust Color" (dark orange brown), a
   Float "Rust Amount" (0.45, with a Range of 0 to 1) and a Float "Scale" (3).
3. Press Space and add a **World Position** node, a **Subgraph** node and a **Get Parameter** node for each
   parameter. Select the Subgraph node and pick **Rust Mask** in its file field: its ports become
   Position, Amount, Scale, Mask Texture and UV.
4. Link World Position into the Rust Mask's **Position**, Rust Amount into **Amount** and Scale into **Scale**. Leave
   Mask Texture empty: the mask then comes from noise. The node's preview shows white rust patches on black metal.
5. Add a **Lerp** node. Link Metal Color into **A**, Rust Color into **B** and the Rust Mask's **Rust** into **T**,
   then link the Lerp into the Surface Output's **Base Color**.
6. Add a **One Minus** node, link Rust into it and it into **Metallic**: bare metal is metallic, rust is not. Add a
   second Lerp from the starter Roughness parameter (set it to 0.3) to a Float 0.9 with the same T, into
   **Roughness**.
7. Select the graph in the Assets panel, click **Create Material**, and drag the material onto a sphere. Change Rust
   Amount on the material and watch the rust grow.

To go further, open a copy of the built-in Rust Graph: it adds a finer Fractal Noise for the rust's grain, darker
pits through **Occlusion**, and an optional Rust Mask texture parameter.

## The Surface Output node

Every shader graph has one Surface Output node. Its inputs are what the surface looks like:

| Input | Default | What it is |
| --- | --- | --- |
| Base Color | white | The surface's color, linear. |
| Alpha | 1 | How see-through it is, for Masked and Transparent materials. |
| Metallic | 0 | 0 for plastic, wood or stone; 1 for metal. |
| Roughness | 0.6 | 0 is a mirror, 1 is chalk. |
| Normal | (0, 0, 1) | The surface's normal in tangent space, for bumps (a normal map's value). |
| Occlusion | 1 | Darkens light that can't reach into cracks (0 to 1). |
| Emission | black | Light the surface gives off, added on top. |
| Custom | (0, 0, 0, 0) | Anything to hand to a Light Output or Indirect Output (a UV, a mask), up to four numbers; read it there with **Surface Value**. See [Lighting the surface yourself](#lighting-the-surface-yourself). |
| Vertex Offset | (0, 0, 0) | Moves each vertex, in meters in the world: waves, wobble, wind. |

An input with nothing linked uses the value typed on the node. **Vertex Offset** runs per vertex, the rest per pixel;
see [Moving vertices](#moving-vertices).

## Nodes

| Group | Nodes |
| --- | --- |
| Input | UV, Mesh UV, Screen UV, World Position, Object Position, World Normal, World Tangent, View Direction, Vertex Color, Time, Front Face, Camera Position, Object Origin, Object Scale |
| Constant | Float, Int, Bool, Vector2, Vector3, Vector4, Color, Math Constant (pi, tau, e, the golden ratio, the square root of 2) |
| Math | Add, Subtract, Multiply, Divide, Power, Minimum, Maximum, Modulo, Step, Negate, One Minus, Reciprocal, Absolute, Square Root, Exponential, Logarithm, Saturate, Sign, Floor, Ceiling, Round, Truncate, Fraction, Clamp, Lerp, Inverse Lerp, Smoothstep, Remap, Posterize |
| Trigonometry | Sine, Cosine, Tangent, Arcsine, Arccosine, Arctangent, Arctangent2, Degrees to Radians, Radians to Degrees |
| Vector | Split, Combine, Swizzle, Dot, Cross, Length, Distance, Normalize, Reflect, Refract, Project, Transform |
| Texture | Sample Texture, Sample Texture Level, Sample Normal Map, Sample Triplanar, Has Texture, Texture Constant |
| Noise | Value Noise, Gradient Noise, Fractal Noise, Cell Noise, Random |
| UV | Tiling and Offset, Rotate, Polar Coordinates, Twirl, Spherize, Flipbook, Parallax, Triplanar Weights |
| Color | Blend, Hue Shift, Saturation, Contrast, Brightness, Invert, Luminance, RGB to HSV, HSV to RGB, sRGB to Linear, Linear to sRGB, Gradient |
| Logic | Compare, Branch, And, Or, Not, All, Any, Is NaN |
| Surface | Fresnel, Rim, Normal from Height, Normal Blend, Normal Strength, Dither, Depth Fade |
| Lighting | Light Output, Indirect Output, Surface Value, Light Direction, Light Color, Light Falloff, Shadow, N dot L, Light Type, Standard Light, Ambient, Baked Light, Reflection, Ambient Occlusion, Main Sun, Standard Indirect |
| Toon | Bands, Ramp, Half Lambert, Toon Specular, Hatching, Halftone |
| Utility | Preview |

Rest the pointer on a node's title to see what it does; [Node reference](#node-reference) below says what each one
takes and gives. A few worth knowing:

- **UV** includes the material's Tiling and Offset; **Mesh UV** is the mesh's own.
- **Time** gives seconds, and also their sine and cosine for things that swing. In the editor it keeps running.
- **Split** gives a vector's parts (x, y, z, w); **Combine** makes a vector from parts; **Swizzle** picks and
  reorders parts by letters (`xyz`, `zx`, `www`).
- **Preview** shows its input in a big preview and passes it on unchanged. Put one anywhere in a chain to look at
  the value there; it costs nothing in the shader.

Some inputs read something useful while nothing is linked to them, instead of a value typed on the node: a
**Sample Texture**'s UV reads the material's UV, a **Fresnel**'s Normal and View read the surface's. Rest the pointer
on the port to see what it reads.

### Port types and links

Ports have types: Float, Int, Bool, Vector2, Vector3, Vector4, Color and Texture. Math nodes take any
of Float, Vector2, Vector3 and Vector4, and follow what is linked into them: Add two Vector3s and you get a Vector3.

A **Texture** comes only from a Texture parameter or a **Texture Constant**, and only goes into the Texture nodes.

A link may **widen** a value: a Float fills all parts of a vector or color, a Vector3 gets a w of 1, an Int or a Bool
becomes a Float. A link never **narrows** one (a Vector3 into a Float input) because which part to keep is your call:
use **Split** or **Swizzle** to say which.

## Parameters

A graph's parameters (in Properties with nothing selected) become the shader's properties. Read one with a **Get
Parameter** node. Types: Float, Int, Bool, Vector2, Vector3, Vector4, Color and Texture.

- **Exposed** parameters show in every material that uses the graph, to set per material, and scripts can set them.
- A parameter that isn't exposed is a fixed value of the graph, written straight into the shader.
- A **Texture** parameter's value is a texture picked from the project. Exposed, each material can pick its own and
  starts with this one; not exposed, every material uses this one.

A shader holds at most 32 properties: exposed parameters, Texture parameters and Texture Constants all count.

**Renaming** an exposed parameter keeps what materials set: the graph remembers the names it had, and a material that
saved a value under an old name still uses it. The next time you change that field on the material, the value moves
to the new name.

Each parameter can also have a **Range** (`0, 1`: the material shows a slider and clamps the value), a **Tooltip** (shown
when the pointer rests on the material's field) and a **Header** (a small heading above its field, to group the ones
after it). See [Parameters](../editor/graph-panel.md#parameters) in the Graph panel.

Scripts set a parameter by its name with spaces and other signs turned into `_`: a parameter called **Rust Amount**
is `Rust_Amount` (the material still shows it as "Rust Amount").

<!-- fragment -->
```csharp
Material mine = GameObject.GetComponent<MeshRenderer>()!.OwnMaterial();
mine.SetFloat("Rust_Amount", 0.8f);
mine.SetColor("Stripe_Color", new Vector3(1f, 0.5f, 0.1f));
```

See [Setting values from scripts](custom-shaders.md#setting-values-from-scripts) for every method.

Names the shader language or Mantra already uses (`dot`, `normalize`, `Sample`...) can't be parameter names; the
Graph panel says so on the parameter.

## Moving vertices

Link something into **Vertex Offset** to move the mesh's vertices: **World Position** and **Time** into a **Sine**
make waves. The nodes that feed Vertex Offset run once per vertex, the rest once per pixel; a node can feed both.

A few inputs only exist in one of the two:

- **Screen UV**, **World Tangent**, **View Direction** and **Front Face** are only known per pixel, so they can't feed
  Vertex Offset. Nor can **Fresnel**, **Rim**, **Normal from Height**, **Parallax**, **Dither**, **Depth Fade**, or a **Transform**
  to or from Tangent space, which use them.
- In Vertex Offset every texture reads white for now. A texture node that feeds it gets a warning that says so.
- **Object Position** is only known per vertex, so it can only feed Vertex Offset.

Linking one the wrong way marks the node with an error that says which.

## See-through graphs

A graph draws see-through when its material's **Alpha Mode** is Transparent: **Alpha** says how solid each pixel is,
with the material's Blend, Refraction and Two Sided settings, as for a [custom shader](custom-shaders.md#see-through-and-cut-out-shaders).
With Masked, pixels whose Alpha is under the material's Alpha Cutoff are cut out.

- **Depth Fade** softens the line where a see-through surface cuts into something solid: water meeting the shore,
  fog or a force field meeting the ground. Link its **Fade** into Alpha (multiply it with your own alpha). Its
  **Distance** is how many meters the fade takes; **Behind** is how far the solid surface is behind each pixel, for
  water that gets darker as it gets deeper. On materials that aren't see-through, in shadows, reflections, bakes and
  node previews, Fade is 1.
- **Dither** makes a screen-door fade that stays solid: link it into Alpha with Alpha Mode Masked.

## Lighting the surface yourself

Mantra lights a graph's surface the way it lights every material, unless the graph has a **Light Output** node. Then
the graph decides how each light falls on it: toon bands, a tinted shade, a sharp highlight, pen hatching, halftone
dots. It is the shader graph form of a `.shader` file's `Light` and `Indirect` functions, so
[Custom lighting](custom-lighting.md) says more about what each value means.

- **Light Output** (Lighting group) takes what **one light** adds to the surface. Its nodes run once for each light
  that reaches the pixel: the sun or moon, and every lamp in range, with each light's falloff and shadow already
  worked out. Mantra adds up what they give.
- **Indirect Output** takes what the light that isn't from a light adds: the scene's ambient light, baked light and
  reflections. Its nodes run once per pixel. A graph without one gets Mantra's own (what **Standard Indirect** gives).

A graph has at most one of each. Without a Light Output the scene's [Shading Style](toon-shading.md) and the material's
Lighting Style light the surface as usual; with one, the graph's own lighting replaces them. Light bakes and
reflection probe captures always use Mantra's own lighting, so editing a graph's lighting never needs a rebake.

### A two-band toon light

1. Make a shader graph and add a **Light Output** and an **Indirect Output** (Space, then type their names).
2. Add **N dot L** and **Shadow**, and **Multiply** them: how much of the light reaches each point, 0 in shade or in
   shadow, 1 facing it.
3. Link that into a **Bands** node (Bands 2, Softness 0.02): the light in two flat steps.
4. Add **Surface Value** and **Light Color**. Multiply Surface Value's **Base Color** by Light Color, then by the
   Bands, and link the result into the Light Output.
5. For the ambient light, multiply **Ambient**'s **Flat** by Surface Value's Base Color and by **Ambient Occlusion**,
   add **Reflection**, and link it into the Indirect Output.

The surface is now lit in two flat bands by the sun and by every lamp, with flat ambient light in its shade. The
**Toon Lighting** subgraph is a fuller version of the same (a tinted shade, a highlight, a rim, a painted ramp) to drop
in front of a Light Output; the Toon Graph and Comic Graph samples show it in use.

### What each output can read

The nodes that feed an output run there, so they can only read what is known there. A node that feeds several
outputs runs in each, with what each knows.

| Nodes | Surface Output | Vertex Offset | Light Output | Indirect Output |
| --- | :---: | :---: | :---: | :---: |
| Light Direction, Light Color, Light Falloff, Shadow, N dot L, Light Type, Standard Light, Toon Specular |  |  | yes |  |
| Ambient, Baked Light, Reflection, Ambient Occlusion, Main Sun, Standard Indirect |  |  |  | yes |
| Surface Value |  |  | yes | yes |
| World Position, World Normal, Camera Position, Time, and nodes with no inputs of their own (math, constants, Bands, Ramp...) | yes | yes | yes | yes |
| Screen UV, View Direction, Fresnel, Rim, Hatching, Halftone | yes |  | yes | yes |
| UV, Mesh UV, Vertex Color, Object Origin, Object Scale, Sample Normal Map, Sample Triplanar, a Transform to or from Object space | yes | yes |  |  |

While the surface is lit, **World Normal** is the normal it is lit with (Surface Output's Normal applied), and
**Fresnel** and **Rim** read it too, so a rim follows the bumps of a normal map.

The material's UV isn't known while the surface is lit, so a texture read there needs a UV linked into it, and reads
the texture's sharpest level. To use a UV (or anything else only the surface knows), link it into Surface Output's
**Custom** and read it back from **Surface Value**'s Custom: a UV comes back in its x and y (Swizzle `xy`). Custom
takes up to four numbers; a smaller value fills the first ones.

Linking a node into an output that can't run it marks it with an error that says where it can go ("Shadow is only
known per light, so it can only feed Light Output").

A parameter can't share its name with a lighting function the graph uses (`Light` when it has a Light Output,
`Bands`, `Ramp`, `Hatching`, `Halftone`...): the parameter is marked, and its name must change ("Band Count" is fine).

### Node previews while lit

A node that only makes sense while the surface is lit shows a ball on its preview, lit by a white test light from the
upper left and a dim sky, and made of what Surface Output gets (its Base Color, Roughness and so on, as the nodes
before it work them out). Around the ball the square is dark gray. The ball shows what the node does to a round
surface: where N dot L falls off, where Bands steps, where Hatching thickens. **Hatching** and **Halftone** draw their
lines and dots at the size they have on a 1080-pixel-high screen.

## Subgraphs

A **subgraph** is a piece of a shader graph kept in its own file, for use in many graphs: a rust mask, a moss-on-top
blend, a scrolling pattern. Make one with **Create > Shader Subgraph** in the Assets panel, or select nodes in a graph
and pick **Make Subgraph** from the right-click menu.

- A subgraph has a **Subgraph Input** node and a **Subgraph Output** node instead of a Surface Output. Their rows,
  edited in Properties, are its ports: each has a name and a type (Float, Vector2, Vector3, Vector4, Color, Int, Bool
  or Texture). A new subgraph starts with one Color row in and one out, linked.
- To use one, add a **Subgraph** node to a graph and pick the file in its Properties. Its ports are the subgraph's
  rows; renaming a row keeps every link. Double-click the node to open the subgraph.
- A subgraph's nodes are copied into each graph that uses it, so it costs the same as having those nodes in the graph.
  Saving a subgraph updates every material whose graph uses it.
- A **Get Parameter** node in a subgraph reads the parameter of the same name in the graph that uses it: a "Rust
  Amount" parameter in the subgraph reads each graph's own "Rust Amount". When the graph has no such parameter, its
  Subgraph node says so.
- A subgraph is not a shader by itself: a material can't use it (it isn't listed in a material's **Shader** field),
  and a game build doesn't compile it, only the graphs that use it. In the Assets panel it shows the graph icon, and in
  the Graph panel its nodes' previews read stand-in values for its inputs: a Vector2 row reads the square's UV, a
  Vector3 its world position, a Float a ramp from 0 at the left to 1 at the right, and a Color the UV as red and green.

## Custom Function

The **Custom Function** node (Utility group) runs GLSL of your own as one node, for what the other nodes can't make.
In its Properties:

- **Name** is shown on the node.
- **Inputs** and **Outputs** list its ports, each with a name and a type. Add and remove rows there; the node's ports
  follow.
- **Source** is **Inline** (the code is written in the node) or **File** (a function in a `.glsl` file).

With **Inline**, **Code** is the body of a function whose arguments are the rows, named as they are (a space becomes
`_`). Read the inputs and set every output:

```glsl
float y = fract(UV.y * Count);
Lines = smoothstep(0.0, 0.15, y) * smoothstep(0.5, 0.35, y);
```

With **File**, pick a `.glsl` file from the Assets folder and name the **Function** to call. It takes the inputs,
then the outputs as `out` arguments, in row order:

```glsl
// Assets/Shaders/Stripes.glsl
void Stripes(in vec2 uv, in float count, out float lines)
{
    float y = fract(uv.y * count);
    lines = smoothstep(0.0, 0.15, y) * smoothstep(0.5, 0.35, y);
}
```

The file is included once however many nodes use it, it can hold several functions and `#include` other files, and
saving it updates every material whose graph uses it. Its functions can call the [helpers custom shaders
have](custom-shaders.md) (`Sample`, `ValueNoise` and so on). A Texture row is the texture's handle: read it with
`Sample(texture, uv)`. The time, UV and positions aren't arguments unless you add rows for them and link the nodes
that give them.

A compiler error in the code shows on the node, with the file and line when it is in a `.glsl` file ("Brushed
Stripes: Stripes.glsl line 3: 'nope' : undeclared identifier"). A game build compiles the code into the shader and
leaves the `.glsl` file out.

## Convert to Shader

**Convert to Shader** (in the Graph panel's toolbar, and in the graph's Properties) writes the graph's GLSL as a
`.shader` file beside it, to go on in code: "Rust.shadergraph" makes "Rust.shader". The shader has the same
properties, under the same names, so a material moved to it (pick the new file in its **Shader** field) keeps every
value it set. It is one-way: the graph stays as it was, and later changes to it don't reach the `.shader` file. A
Custom Function's `.glsl` file is included by its path from the Assets folder.

## Errors

A graph with a problem shows it where it is: the node or link is marked in red, the Graph panel's toolbar counts the
problems, and the graph's Properties lists them with the node's name ("Screen UV: Screen UV is only known per pixel,
so it can't feed Vertex Offset"). Objects keep their last working look until the graph works again; one that has never
worked draws in magenta, as a [custom shader](custom-shaders.md#making-a-shader) does.

## Previews

The Graph panel shows what a graph does as you build it.

**Node previews.** Every node with an output shows its value in a square under its ports, worked out per pixel on a
flat square:

- A Float shows as gray: 0 is black, 0.5 is mid gray, 1 is white. Values below 0 show as black and above 1 as
  white.
- A Vector2 shows as red and green, and a Vector3 or Vector4 as red, green and blue (a Vector4's w is left out).
- A Color shows as the color itself.
- On the square, **UV**, **Mesh UV** and **Screen UV** go from (0, 0) at the top-left to (1, 1) at the bottom-right.
  **World Position** goes from (-0.5, -0.5) at the bottom-left to (0.5, 0.5) at the top-right, on the XY plane.
  The normal and **View Direction** face you, so a pattern made from positions or UVs shows clearly.
- Parameters show with the values in the graph's parameter list, not a material's.
- **Object Position** only exists per vertex, so it has no preview, and nor do the nodes it feeds.
- Nodes only known while the surface is lit (Light Direction, Shadow, Surface Value, and what they feed) show a lit
  ball instead: see [Node previews while lit](#node-previews-while-lit).

Previews change a moment after each edit, once the preview shader has compiled in the background. They get more
pixels when they are shown bigger (zoomed in, on a high-DPI screen, or in a Preview node), so they stay sharp; in
very big graphs that sharpening is held back to keep previews quick. A graph that uses
**Time** keeps its previews moving, ten times a second. Only nodes on screen are drawn. To hide one node's preview
and keep the node small, right-click it and pick **Hide Preview**. **Show Preview** brings it back.

**The surface preview.** A box in the panel's bottom-left corner shows the whole surface as the Scene view draws it,
lit the way material thumbnails are. Drag in it to turn the shape. Right-click it to pick the shape: **Sphere**,
**Cube** or **Quad**. The shape is saved with the graph. **Preview** in the toolbar hides or shows the box. Until the graph's shader has
compiled for the first time (a moment after opening a graph that changed), the shape shows the standard look with
**Compiling...** under it.

In the Assets panel, a shader graph's thumbnail, and a `.shader` file's, is a sphere drawn with it at its default
values.

## Seeing the code

**Generated Code** (in the Graph panel's toolbar, and in the graph's Properties) opens the GLSL Mantra compiles for
the graph in your code editor: the graph's own code, starting at its `#line 1`, inside the engine's lighting pass.
Each variable is named after the node that made it, so it is a good way to see what a node does. It is a copy to read:
edits to it change nothing, so edit the graph.

## Settings

With nothing selected, Properties shows the graph's settings:

| Setting | Default | Description |
| --- | --- | --- |
| Ray Tracing | On | Draws the shader in ray-traced reflections and light bakes. Turn it off for shaders that only make sense on screen; reflections then show the material's standard look. |
| Preview Shape | Sphere | The shape of the surface preview in the Graph panel (also picked by right-clicking the preview). |

## Node reference

Every node, by group. A port with no name of its own is called In or Out here. In the Graph panel, rest the pointer
on an input to see its type and, for some, what it reads while nothing is linked.

### Input

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Camera Position |  | Out | Where the camera is, in the world (meters). |
| Front Face |  | Out | True where the camera sees the side the mesh's normals point to (for two-sided materials). |
| Mesh UV |  | Out | The mesh's texture coordinates as they are, without the material's Tiling and Offset. |
| Object Origin |  | Out | Where the object is: its Transform's position in the world. The same for every pixel of it, so each object can look a little different. |
| Object Position |  | Out | Where the vertex is in the mesh's own space (the same wherever the object is). Only in Vertex Offset. |
| Object Scale |  | Out | How big the object is: its scale along each of its own axes (with its parents' scale), so patterns can keep their size on stretched objects. |
| Screen UV |  | Out | Where the pixel is on screen: (0, 0) top-left, (1, 1) bottom-right. |
| Time |  | Time, Sine, Cosine | Seconds: the game's time while playing; in the editor it keeps running. Also its sine and cosine, for things that swing. |
| UV |  | Out | The mesh's texture coordinates, with the material's Tiling and Offset (in Vertex Offset: the mesh's own). |
| Vertex Color |  | Out, Alpha | The mesh's vertex colors, linear (white when it has none), and their alpha (1 when it has none). |
| View Direction |  | Out | The direction from the surface toward the camera, normalized. |
| World Normal |  | Out | The direction the mesh's surface faces, in the world (its smooth normal). |
| World Position |  | Out | Where the point is in the world, in meters (in Vertex Offset: before it moves). |
| World Tangent |  | Tangent, Sign | The mesh's tangent in the world (zero if the mesh has none), and the sign of its bitangent. |

### Constant

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Bool |  | Out | True or false. |
| Color |  | Out | A color, with alpha. |
| Float |  | Out | A number. |
| Int |  | Out | A whole number. |
| Math Constant |  | Out | Pi, Tau (a whole turn in radians), E, the golden ratio or the square root of 2. |
| Vector2 |  | Out | Two numbers. |
| Vector3 |  | Out | Three numbers. |
| Vector4 |  | Out | Four numbers. |

### Math

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Absolute | In | Out | In without its sign: -2 gives 2. |
| Add | A, B | Out | A + B. |
| Ceiling | In | Out | In rounded up to a whole number. |
| Clamp | In, Min, Max | Out | In kept between Min and Max. |
| Divide | A, B | Out | A divided by B. |
| Exponential | In | Out | E to the power of In. |
| Floor | In | Out | In rounded down to a whole number. |
| Fraction | In | Out | What comes after the point: 2.75 gives 0.75 (repeats 0..1, for stripes and tiling). |
| Inverse Lerp | A, B, Value | Out | How far Value is from A to B: 0 at A, 1 at B (not kept between them). |
| Lerp | A, B, T | Out | From A to B by T: A at 0, B at 1, halfway at 0.5. |
| Logarithm | In | Out | The natural logarithm of In (above zero). |
| Maximum | A, B | Out | The larger of A and B. |
| Minimum | A, B | Out | The smaller of A and B. |
| Modulo | A, B | Out | What is left of A after taking away B as many times as it fits (it repeats from 0 to B). |
| Multiply | A, B | Out | A times B (part by part for vectors: a color times a color tints it). |
| Negate | In | Out | -In. |
| One Minus | In | Out | 1 - In: turns 0..1 around (a mask inside out). |
| Posterize | In, Steps | Out | In cut into Steps flat bands between 0 and 1. |
| Power | A, B | Out | A to the power of B. A below zero gives nothing useful. |
| Reciprocal | In | Out | 1 / In. |
| Remap | In, From Min, From Max, To Min, To Max | Out | In moved from one range to another: From Min becomes To Min, From Max becomes To Max (not kept inside). |
| Round | In | Out | In rounded to the nearest whole number. |
| Saturate | In | Out | In kept between 0 and 1. |
| Sign | In | Out | -1 below zero, 0 at zero, 1 above. |
| Smoothstep | Edge 1, Edge 2, In | Out | 0 below Edge 1, 1 above Edge 2, and a smooth ramp between: a soft cut. |
| Square Root | In | Out | The number that times itself makes In. |
| Step | Edge, In | Out | 0 where In is below Edge, 1 from Edge up: a hard cut. |
| Subtract | A, B | Out | A - B. |
| Truncate | In | Out | In without what comes after the point (toward zero). |

### Trigonometry

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Arccosine | In | Out | The angle (radians) whose cosine is In (-1 to 1). |
| Arcsine | In | Out | The angle (radians) whose sine is In (-1 to 1). |
| Arctangent | In | Out | The angle (radians) whose tangent is In. |
| Arctangent2 | Y, X | Out | The angle (radians, -pi to pi) of the direction (X, Y): for turning UVs into angles. |
| Cosine | In | Out | The cosine of an angle in radians. |
| Degrees to Radians | In | Out | An angle in degrees, in radians (180 degrees is pi). |
| Radians to Degrees | In | Out | An angle in radians, in degrees. |
| Sine | In | Out | The sine of an angle in radians: swings between -1 and 1. |
| Tangent | In | Out | The tangent of an angle in radians. |

### Vector

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Combine | X, Y, Z, W | XYZW, XYZ, XY | Numbers put together into a Vector4, and its first three and two parts as a Vector3 and a Vector2. |
| Cross | A, B | Out | The direction at right angles to both A and B. |
| Distance | A, B | Out | How far apart two points are. |
| Dot | A, B | Out | How much two directions agree: 1 the same way, 0 across, -1 opposite (for normalized vectors). |
| Length | In | Out | How long a vector is. |
| Normalize | In | Out | The same direction, one long. |
| Project | A, B | Out | The part of A that lies along B. |
| Reflect | In, Normal | Out | A direction In bounced off a surface facing Normal (normalized). |
| Refract | In, Normal, Ratio | Out | A direction In bent going through a surface facing Normal; Ratio is the outside's index of refraction over the inside's (air into glass: 1 / 1.5). |
| Split | In | X, Y, Z, W | A vector's parts as numbers: X, Y, Z and W (R, G, B and A of a color). Parts it doesn't have give 0. |
| Swizzle | In | Out | Picks and reorders parts of a vector by letters: "zyx" turns it around, "xx" doubles X, "w" takes W. rgba works too. |
| Transform | In | Out | A point, direction or normal from one space to another: World, Object (the object's own), View (the camera's) or Tangent (the surface's, as normal maps are). |

### Texture

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Has Texture | Texture | Out | True when the material set this texture (one not set reads white): for a look that changes when there's no texture. |
| Sample Normal Map | Texture, UV, Strength | Normal | Reads a normal map at a UV: the bumps it paints, as a normal for Surface Output's Normal. Strength scales the bumps (0: flat). Flat where no texture is set. |
| Sample Texture | Texture, UV | RGBA, R, G, B, A | Reads a texture at a UV (unlinked: the material's UV): its color and each channel. White where no texture is set. |
| Sample Texture Level | Texture, UV, Level | RGBA, R, G, B, A | Reads a texture at a UV and a chosen mip level (0: the sharpest; each level is half as sharp). For blurring, or reads inside branches. |
| Sample Triplanar | Texture, Position, Normal, Scale | RGBA | A texture projected along the world's three axes and blended by the normal, for surfaces with no good UVs (rocks, cliffs). Scale: repeats per meter. |
| Texture Constant |  | Out | A texture picked here, the same on every material that uses the graph (for a fixed pattern or noise). For one each material picks, use a Texture parameter. |

### Noise

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Cell Noise | Position, Scale | Out | Cells around random points (Voronoi): the distance to the nearest point, 0 at a point and rising toward the cells' edges. Scales, cracks, foam. |
| Fractal Noise | Position, Scale, Octaves | Out | Layers of value noise, each twice as fine and half as strong (Octaves of them): rough natural detail like rock, clouds or rust, from 0 to 1. |
| Gradient Noise | Position, Scale | Out | Smooth noise from 0 to 1 that wanders more evenly than Value Noise (no blocky look): clouds, wobbles, dirt. Position: a UV (2D) or a world position (3D). |
| Random | Position | Out | A random number from 0 to 1 for each point (the same point always gives the same number). Floor a position first for one number per cell, or feed Object Origin for one per object. |
| Value Noise | Position, Scale | Out | Smooth noise from 0 to 1: soft blobs about 1/Scale apart. Position: a UV (2D, unlinked: the material's UV) or a world position (3D). |

### UV

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Flipbook | UV, Columns, Rows, Frame | Out | The UVs of one frame of a sprite sheet (Columns x Rows frames, read left to right, top to bottom). Feed Time times a frame rate to Frame to play it. |
| Parallax | UV, Height, Amount | Out | Shifts UVs by a height (0 deep, 1 high; from a height map) so raised parts seem to stand out as the view turns. Amount: how deep the effect is, in UV units. |
| Polar Coordinates | UV, Center | Out | UVs around Center as distance and angle: X is how far from Center (1 at 0.5 away), Y goes once around from 0 to 1. Rings, rays, radial wipes. |
| Rotate | UV, Center, Degrees | Out | Turns UVs around Center by Degrees (feed Time for a spinning texture). |
| Spherize | UV, Center, Strength | Out | Bulges UVs out from Center as if seen through a ball (Strength below 0 pinches them in). |
| Tiling and Offset | UV, Tiling, Offset | Out | UV times Tiling, plus Offset: repeats a texture more often (Tiling 2: twice each way) and slides it (scroll it with Time). |
| Triplanar Weights | Normal, Sharpness | Out | How much each of the world's axes faces along the normal (X, Y, Z adding up to 1): blend three projections of anything, as Sample Triplanar does for one texture. Sharpness: how hard the edges between them are. |
| Twirl | UV, Center, Strength | Out | Swirls UVs around Center: the further out, the more they turn (Strength in turns per UV unit; below 0 the other way). |

### Color

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Blend | Base, Blend Color, Opacity | Out | Puts Blend over Base the way Mode says (Multiply darkens, Screen lightens, Overlay adds contrast...), as much as Opacity says (0: Base as it is). |
| Brightness | In, Stops | Out | Makes the color lighter or darker in stops, as a camera's exposure does: +1 twice as bright, -1 half. |
| Contrast | In, Amount | Out | Spreads values away from middle gray (above 1) or toward it (below 1): 1 as it is. |
| Gradient | Time | Out | A ramp of colors (up to 8 keys, set in Properties) read at Time from 0 to 1: color by height or by a noise, heat maps, toon steps. |
| HSV to RGB | HSV | Out | Hue (0 to 1 around the color wheel), saturation and value in X, Y and Z, as a color. |
| Hue Shift | In, Degrees | Out | Turns the color around the color wheel by Degrees (120: red becomes green), keeping how light and how strong it is. |
| Invert | In | Out | 1 minus each channel: black becomes white, red becomes cyan. Alpha is kept. |
| Linear to sRGB | In | Out | Linear values to sRGB, as paint programs write colors (for math that expects them). |
| Luminance | In | Out | How bright the color looks, as one number (green counts most, blue least). |
| RGB to HSV | In | HSV | A color as hue (0 to 1 around the color wheel), saturation and value, in X, Y and Z. |
| Saturation | In, Amount | Out | How colorful: 1 as it is, 0 gray, above 1 stronger. |
| sRGB to Linear | In | Out | A color as paint programs and web colors write it (sRGB) to the linear values lighting uses. |

### Logic

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| All | In | Out | True when every part of In is not zero. |
| And | A, B | Out | True when A and B are both true. |
| Any | In | Out | True when any part of In is not zero. |
| Branch | Condition, True, False | Out | True when Condition is true, else False. |
| Compare | A, B | Out | True when A compares with B the way Operation says (A < B, A == B...). |
| Is NaN | In | Out | True when In is not a number (NaN: what 0 / 0 or the square root of a negative gives), to catch broken math. |
| Not | In | Out | True when In is false, false when it is true. |
| Or | A, B | Out | True when A or B (or both) is true. |

### Surface

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Depth Fade | Distance | Fade, Behind | For see-through materials: 0 where the surface meets what is behind it, rising to 1 over Distance (meters), for soft edges where water, fog or a force field cuts into the ground (into Alpha). Behind: how far that is, in meters (deep water darker). On materials that aren't see-through, and in previews, the fade is 1. |
| Dither | In | Out | A screen-door fade: 1 on a share of the pixels as large as In (0 to 1), 0 on the rest, in a fine even pattern. Into Alpha with the material's Alpha Mode Masked, for fades that stay solid. |
| Fresnel | Normal, View, Power | Out | 0 where the surface faces the camera, rising to 1 where it turns away (its outline): glass, soap bubbles, force fields. Power: how thin the edge is. While lit, it reads the normal the surface is lit with. |
| Normal Blend | A, B | Normal | Two normals' bumps together (a detail normal map over a base one), keeping both. |
| Normal from Height | Height, Strength | Normal | Bumps from a height (a noise, a pattern, a texture's channel): a normal for Surface Output's Normal. Strength: how high the height's 1 stands, in meters. |
| Normal Strength | In, Strength | Normal | A normal's bumps made stronger (above 1) or flatter (below 1; 0 flat). |
| Rim | Normal, View, Width, Softness | Out | A band along the outline as seen from the camera, Width wide (0 to 1, 0: none) with Softness blurring its inner edge: rim lights, outlines, shields. Into Light Output: a toon rim, from the normal the surface is lit with. |

### Lighting

These feed a Light Output or an Indirect Output: see [Lighting the surface yourself](#lighting-the-surface-yourself).

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Ambient |  | Ambient, Flat | The scene's ambient light (sky, gradient or color) arriving at the surface's normal; 0 with none. Flat: the same averaged over every direction, with no shading from it at all. Only into Indirect Output. |
| Ambient Occlusion |  | Out | Ambient occlusion: Surface Output's Occlusion times the screen's. 1 none ... 0 no ambient light reaches. Only into Indirect Output. |
| Baked Light |  | Baked, Flat | Light baked into probe volumes (bounced light) arriving at the surface's normal; 0 with none. Flat: the same averaged over every direction. Only into Indirect Output. |
| Indirect Output | Color |  | What the ambient light, baked light and reflections add to the surface: with one, the graph lights that part itself (without one, Mantra adds its own). Unlinked: the color set here. |
| Light Color |  | Out | The light arriving: its color times its brightness, after its distance and cone falloff, scaled so that Base Color times it times N dot L is a plain matte surface. Shadows aren't in it (see Shadow). Only into Light Output. |
| Light Direction |  | Out | The direction from the surface toward the light, normalized. Only into Light Output. |
| Light Falloff |  | Out | The light's distance and cone falloff on its own, 0 to 1 (1 for the sun and moon): for falloff in steps. Light Color has it already. Only into Light Output. |
| Light Output | Color |  | What one light adds to the surface, sent toward the camera: with one, the graph lights its surface itself. It runs once for each light that reaches the pixel. Unlinked: the color set here. |
| Light Type |  | Sun, Point, Spot, Main Sun | Which kind of light it is: the sun or moon (a Directional Light), a Point or a Spot light. Main Sun: the scene's main sun or moon (the first Directional Light with shadows). Only into Light Output. |
| Main Sun |  | N dot L, Shadow | The scene's main sun's (or moon's) N dot L and Shadow here, to shade or ink the ambient light to match it. With no sun or moon: N dot L -1, Shadow 0. Only into Indirect Output. |
| N dot L |  | Out | How much the surface faces the light (the normal dot the light's direction): 1 facing it, 0 edge on, below 0 turned away (not clamped). Only into Light Output. |
| Reflection |  | Out | What the surface reflects (reflection probes, the sky, screen-space and ray-traced reflections), already weighted by its metallic, roughness and the angle it is seen at: add it as it is. Only into Indirect Output. |
| Shadow |  | Out | 1 lit ... 0 in shadow: every shadow method combined. 0 on the side turned away from the light. Only into Light Output. |
| Standard Indirect |  | Out | What Mantra's own lighting adds for the ambient light, baked light and reflections (what it adds when a graph has no Indirect Output). Only into Indirect Output. |
| Standard Light |  | Out | What Mantra's own (realistic) lighting gives for this light: a smooth falloff across the surface and a highlight from its roughness and metallic, in its shadow. Blend toward it to keep some realism. Only into Light Output. |
| Surface Value |  | Base Color, Metallic, Roughness, Occlusion, Normal, Custom | What Surface Output got, ready for lighting (Base Color with the renderer's Tint, Normal in the world with Surface Output's Normal applied). Custom: Surface Output's Custom, to hand anything else over (a UV, a mask). Only into Light Output or Indirect Output. |

### Toon

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Bands | In, Bands, Softness | Out | In (0: no light, 1: all of it) in flat bands: 0 where In is 0 or less, then Bands equal steps up to 1 (1: lit or not; 2: lit, half lit or not). Softness (0 to 0.5) blurs each band's edge; small values look inked. |
| Half Lambert | N dot L | Out | Light wrapped around the far side, from N dot L: 1 facing the light, 0.25 edge on, 0 straight away from it. Softer than N dot L, so the shade starts further round. |
| Halftone | Darkness, Size, Screen UV | Out | Halftone dots, as a printed comic's, drawn on screen: how much ink covers the pixel, 0 to 1. Darkness 0 to 1 grows the dots until they merge. Size: pixels between dots, as if the screen were 1080 pixels high. In reflections: the share of ink the dots cover. |
| Hatching | Darkness, Spacing, Screen UV | Out | Pen hatching drawn on screen: how much ink covers the pixel, 0 to 1. Darkness 0 to 1: none at 0, then diagonal lines that thicken, then a second set across them past 0.5. Spacing: pixels between lines, as if the screen were 1080 pixels high. In reflections: the share of ink the lines cover. |
| Ramp | Texture, In, No Texture | Out | A gradient texture (left: no light, right: full light) read at In, 0 to 1: its color there, for bands and colors painted by hand. No Texture: what it gives where the material set no texture (bands from the Bands node, say). |
| Toon Specular | Size, Softness | Out | A flat, sharp-edged highlight from the light, 0 to 1: a spot where the surface mirrors the light toward the camera. Size: how big (1: about a satin surface's; bigger on rougher surfaces, none above Roughness 0.85). Softness as Bands. Only into Light Output. |

### Surface Output

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Surface Output | Base Color, Alpha, Metallic, Roughness, Normal, Occlusion, Emission, Custom, Vertex Offset |  | What the surface is made of at each pixel, and how far each vertex moves. Every shader graph has one. Custom: anything to hand to Light Output and Indirect Output (read with Surface Value). |

### Utility

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Preview | In | Out | Shows its input in a big preview and passes it on unchanged (it costs nothing in the shader). |
| Custom Function | Its Inputs rows | Its Outputs rows | Your own GLSL, written in the node or a function in a `.glsl` file. See [Custom Function](#custom-function). |

### Subgraph

| Node | Inputs | Outputs | What it does |
| --- | --- | --- | --- |
| Subgraph | The subgraph's input rows | The subgraph's output rows | Uses a shader subgraph file as one node. See [Subgraphs](#subgraphs). |
| Subgraph Input |  | One per row | In a subgraph: the values the Subgraph node using it takes in. |
| Subgraph Output | One per row |  | In a subgraph: the values the Subgraph node using it gives out. |
