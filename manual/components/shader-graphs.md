# Shader graphs

A **shader graph** is a [custom shader](custom-shaders.md) made from nodes instead of code. Link a few nodes (a
color, the time, a sine, a mix) into the **Surface Output** node, and the surface looks that way, lit by every light,
shadow, baked light, reflection and fog in the scene, exactly as a shader written in code is.

A shader graph is a `.shadergraph` file. Mantra turns it into the same GLSL a `.shader` file holds, so everything a
custom shader does, a graph does too: a [material](materials.md) picks it in its **Shader** field and shows its
fields, it draws opaque, Masked and Transparent materials, it changes while the game runs as you edit it, it shows in
ray-traced reflections and light bakes, and game builds ship it compiled.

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
| Vertex Offset | (0, 0, 0) | Moves each vertex, in meters in the world: waves, wobble, wind. |

An input with nothing linked uses the value typed on the node. **Vertex Offset** runs per vertex, the rest per pixel;
see [Moving vertices](#moving-vertices).

## Nodes

| Group | Nodes |
| --- | --- |
| Input | UV, Mesh UV, Screen UV, World Position, Object Position, World Normal, World Tangent, View Direction, Vertex Color, Time, Front Face |
| Constant | Float, Int, Bool, Vector2, Vector3, Vector4, Color, Math Constant (pi, tau, e, the golden ratio, the square root of 2) |
| Math | Add, Subtract, Multiply, Divide, Power, Minimum, Maximum, Modulo, Step, Negate, One Minus, Reciprocal, Absolute, Square Root, Exponential, Logarithm, Saturate, Sign, Floor, Ceiling, Round, Truncate, Fraction, Clamp, Lerp, Inverse Lerp, Smoothstep, Remap, Posterize |
| Trigonometry | Sine, Cosine, Tangent, Arcsine, Arccosine, Arctangent, Arctangent2, Degrees to Radians, Radians to Degrees |
| Vector | Split, Combine, Swizzle, Dot, Cross, Length, Distance, Normalize, Reflect, Refract, Project |

Rest the pointer on a node's title to see what it does. A few worth knowing:

- **UV** includes the material's Tiling and Offset; **Mesh UV** is the mesh's own.
- **Time** gives seconds, and also their sine and cosine for things that swing. In the editor it keeps running.
- **Split** gives a vector's parts (x, y, z, w); **Combine** makes a vector from parts; **Swizzle** picks and
  reorders parts by letters (`xyz`, `zx`, `www`).

### Port types and links

Ports have types: Float, Int, Bool, Vector2, Vector3, Vector4 and Color. Math nodes take any
of Float, Vector2, Vector3 and Vector4, and follow what is linked into them: Add two Vector3s and you get a Vector3.

A link may **widen** a value: a Float fills all parts of a vector or color, a Vector3 gets a w of 1, an Int or a Bool
becomes a Float. A link never **narrows** one (a Vector3 into a Float input) because which part to keep is your call:
use **Split** or **Swizzle** to say which.

## Parameters

A graph's parameters (in Properties with nothing selected) become the shader's properties. Read one with a **Get
Parameter** node. Types: Float, Int, Bool, Vector2, Vector3, Vector4 and Color.

- **Exposed** parameters show in every material that uses the graph, to set per material, and scripts can set them.
  Up to 16 per graph.
- A parameter that isn't exposed is a fixed value of the graph, written straight into the shader.

Each parameter can also have a **Range** (`0, 1`: the material shows a slider and clamps the value), a **Tooltip** (shown
when the pointer rests on the material's field) and a **Header** (a small heading above its field, to group the ones
after it). See [Parameters](../editor/graph-panel.md#parameters) in the Graph panel.

Scripts set a parameter by its name with spaces and other signs turned into `_`: a parameter called **Rust Amount**
is `Rust_Amount` (the material still shows it as "Rust Amount").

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
  Vertex Offset.
- **Object Position** is only known per vertex, so it can only feed Vertex Offset.

Linking one the wrong way marks the node with an error that says which.

## Errors

A graph with a problem shows it where it is: the node or link is marked in red, the Graph panel's toolbar counts the
problems, and the graph's Properties lists them with the node's name ("Screen UV: Screen UV is only known per pixel,
so it can't feed Vertex Offset"). Objects keep their last working look until the graph works again; one that has never
worked draws in magenta, as a [custom shader](custom-shaders.md#making-a-shader) does.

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
