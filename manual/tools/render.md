# Rendering from the command line

`mrender` renders a scene through a camera to a PNG, with no editor and no window: for screenshots in docs and store
pages, before/after pictures of a change, and checking scenes in build scripts. It runs on any Vulkan device, a
software one included, so it works on servers and CI machines without a GPU.

It is built with Mantra (`src/Mantra.RenderTool`); run it with `dotnet mrender.dll` from its build folder, or put that
folder on your path.

## Examples

    # The scene's first camera, 1280 x 720, to Level.png
    mrender Assets/Scenes/Level.scene

    # Full HD through the object named "Trailer Camera", to a chosen file
    mrender Assets/Scenes/Level.scene --camera "Trailer Camera" --size 1920x1080 --out shots/trailer.png

    # A camera placed by hand, with the terrain's contour lines drawn
    mrender Assets/Scenes/Island.scene --from 0,300,-400 --to 0,0,0 --fov 50 --terrain contours

    # After two seconds of physics (and scripts, when the project's scripts are built)
    mrender Assets/Scenes/Tower.scene --simulate 2

    # Six seconds of film at 30 pictures a second, after 8 frames to settle: walk_1.png to walk_180.png
    mrender Assets/Scenes/Walk.scene --play 30 --frames 188 --keep 180 --out walk.png

A scene's project is the folder above its `Assets` folder; its materials, textures, skies, models, prefabs and terrains
are found there. When the project's scripts have been built (by opening it in the editor), their components load
too; otherwise they are left empty and a warning says so.

## Options

| Option | Default | What it does |
| --- | --- | --- |
| `<scene>` | | A `.scene` file, a scene name in the project's `Assets/Scenes`, or a [built-in test scene](test-scenes.md): `default`, `stress`, `physics`, `characters`, `terrain`, `foliage`, `lod`. |
| `--set <key>=<value>` | | Change a built-in scene's setting, such as `--set grass.density=12`. Any number of times. |
| `--help-scenes` | | List the built-in scenes and their settings. |
| `--out <file.png>` | the scene's name | Where to write the image. |
| `--size <W>x<H>` | `1280x720` | The image size in pixels. |
| `--camera <name>` | the first camera | Render through the camera on the object with this name. |
| `--from <x,y,z>` `--to <x,y,z>` | | Place the camera by hand: its position, and the point it looks at. It keeps the scene camera's effects (reflections, anti-aliasing, bloom and so on) when the scene has a camera. |
| `--fov <degrees>` | `60` | The field of view for `--from`. |
| `--far <meters>` | the camera's (`20000` for `--from`) | The camera's Far Clip: nothing further is drawn. |
| `--far-shape <shape>` | the camera's (`round` for `--from`) | `round` or `flat`: whether the view ends Far Clip from the camera in every direction or on a flat plane ahead (see [Round or flat far end](../components/camera.md#round-or-flat-far-end)). |
| `--occlusion <mode>` | `on` | `on`, `off` or `count`: the camera's [occlusion culling](../components/occlusion-culling.md). `count` draws everything but still counts what it would leave out. The objects, plants, grass and lights it hid are printed after the image. |
| `--exposure <ev100>` | the camera's | Override the exposure: a fixed one, also for cameras set to Auto exposure. |
| `--reflections <method>` | the camera's | The camera's [reflections](../components/reflections.md): `probes`, `screen`, `hybrid` or `rays`. |
| `--lighting <mode>` | `lit` | `lit`, `unlit`, `headlight` (lit plus a light at the camera) or `lightcount` (the light heat map), `reflections` (where reflections come from), `rayscene` (the ray scene; see [draw modes](../editor/draw-modes.md#the-ray-scene)), `lodlevels` (each object in its [level of detail](../components/level-of-detail.md)'s color) or `normals` (which way surfaces face). |
| `--wireframe <mode>` | `off` | `off`, `overlay` (the edges of the visible triangles over the image) or `only` (the edges of every triangle alone, on a dark background). See [Scene view draw modes](../editor/draw-modes.md). |
| `--anti-aliasing <mode>` | the project's | `none`, `fxaa`, `smaa`, `msaa2x`, `msaa4x`, `msaa8x` or `taa` (see [Graphics settings](../scripting/graphics.md#anti-aliasing)). Without it, the project's **Settings > Graphics** choice, else `msaa4x`. `--aa` for short. |
| `--render-scale <share>` | `1` | Draw at this share of the image size, 0.5 to 2, and scale to it (see [Render scale](../scripting/graphics.md#render-scale)). Below 1, add `--aa taa` and more `--frames` (24 or so) for the sharpest picture. |
| `--soft-shadows <level>` | the project's | How lights with `Soft` shadows draw them: `low`, `medium`, `high` or `raytraced` (see [Graphics settings](../scripting/graphics.md#soft-shadows)). Without it, the project's **Settings > Graphics** choice, else `medium`. |
| `--clouds <quality>` | the project's | How the Atmosphere sky's [clouds](../scripting/clouds.md#quality) are drawn: `off`, `flat` or `volumetric`. |
| `--terrain <overlay>` | `none` | Draw a terrain overlay: `hillshade`, `slope`, `contours` or `streaming` (see [Terrain](../components/terrain.md#seeing-the-shape)). |
| `--contours <meters>` | from the view | The contour spacing for `--terrain contours`. |
| `--frames <n>` | `8` | Frames rendered before the image is kept, so anti-aliasing and auto exposure settle. A [big terrain](../components/terrain-streaming.md) is also drawn again until its detail around the camera is all in. |
| `--move <dx,dy,dz>` | | Slide the camera this many meters each frame, still looking the same way, to see how effects that blend frames (anti-aliasing, reflections, fog) hold up in motion. |
| `--keep <n>` | `1` | Write each of the last `n` frames (`name_1.png` to `name_n.png`) instead of only the last. With `--move`, a short sequence to compare frame by frame. |
| `--simulate <seconds>` | `0` | Play the scene this long before the picture. |
| `--play <fps>` | | Keep playing the scene while it is drawn, one step of 1/fps seconds a frame. With `--keep` the pictures are a film. |
| `--project <folder>` | | The project, when the scene file is not inside one. |
| `--verbose` | | Also print the graphics setup steps. |

It prints one line for each file it wrote. The exit code is 0 on success, 1 for a mistake in the options and 2 when
the scene or the camera can't be found.
