# Counting GPU work

The profiler times every render pass on the GPU. Times are what players feel, but they depend on the GPU, its
drivers, its clocks and whatever else is running, so a 3% change can be noise. On a software GPU (such as Mesa's
llvmpipe, common on build servers) pass times say little about real hardware at all.

So a profiling run can also have the GPU **count** what each pass did:

| Count | What it is |
| --- | --- |
| pixels | Fragment shader runs: every pixel shaded, overdraw included. |
| vertices | Vertex shader runs. |
| triangles | Triangles (and lines) that reached clipping. |
| compute | Compute shader threads (clustering, ambient occlusion, bloom, terrain detail selection...). |

For the same scene and view these counts are the same on every GPU, every run. A change in them is real wherever it
was measured: if a change to a shader setting doubles the Forward pass's pixels, it will cost on any hardware.

## Turning it on

Add `--profile-gpu-work` to a command-line profiling run:

    Mantra.Editor --profile-run 300 --profile-scene stress --profile-gpu-work

The report then has a GPU WORK table, one row per main pass and a total:

    GPU WORK (median per frame, counted by the GPU: the same on any GPU, so compare these on a software one)
      pass                 pixels  vertices triangles   compute
      Shadows             111.50k   198.05k   207.96k         0
      Prepass             244.30k   182.02k   225.97k         0
      Forward             583.32k   182.02k   225.97k         0
      ...

`mprof compare` compares them like any other counter (as `GpuWork.<pass>.<count>`), so a before/after pair of runs
shows exactly which pass does more or less work.

A water's planar reflection draws the scene a second time in a view of its own. Its work has two rows:
`PlanarReflection.Shadows` (that view's own shadow maps: those of point and spot lights, since it shares the camera's
sun shadows) and `PlanarReflection.Scene` (everything else it draws). Add them up for the whole reflection.

Counting has a cost on a software GPU (the passes it counts run slower there; on real GPUs it costs next to nothing),
so it is off unless asked for, and the pass times of a counted run should only be compared with another counted run.
