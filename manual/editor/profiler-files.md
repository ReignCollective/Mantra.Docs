# Saved profiler files

The Profiler panel (**Window > Profiler**) saves what it records into your project's `Library/Profiler` folder, on
this computer only. Nothing there goes into source control. Over time it fills up with:

| Folder | What is in it |
|---|---|
| `Library/Profiler/Captures` | Captures saved with **File > Save Capture**, **Capture to File** and **Capture Next Frame (Deep)**, each with a summary (`.summary.json`), a text report and any exports (`.trace.json`, `.csv`) beside it |
| `Library/Profiler/Rolling` | Rolling recordings, saved when performance drops or when you press F9 (**Save Last 2 Minutes**) |
| `Library/Profiler/Benchmarks` | Benchmark runs along a Motion Path (**File > Run Benchmark**) |
| `Library/Profiler` | Reports from **File > Save Report** (`profile_<date>.txt` and `latest.txt`) and command-line profiling runs (`run_<date>.mprof` and its report) |

## Deleting them all

**File > Delete All Saved Captures...** in the Profiler panel removes every saved capture, rolling recording, benchmark
run and report in one go. It first asks you to confirm and shows how many files there are and how much space they
take, since deleted files cannot be brought back.

It keeps:

- the Profiler settings (`Library/Profiler/rolling.json`, the **Settings > Profiler** page),
- a capture still being written by **Capture to File** (stop it first to delete it too),
- the budgets file for profiling runs, `Profiler/budgets.json`, which lives in the project, not in `Library`.

If a capture you deleted was open in the panel, the panel goes back to the live frames. A file another program has
open is skipped, and the status bar says how many were.

The item is greyed out when nothing is saved.
