# Mantra.Docs

The manual and scripting reference for the Mantra game engine and editor.

Read it online at https://reigncollective.github.io/Mantra.Docs/, or start reading here at [index.md](index.md), or jump straight to:

- [Scripting](manual/scripting/index.md): writing C# components, the lifecycle, input, time, physics events
- [Components](manual/components/index.md): every built-in component, its properties and working examples

## How this repository is laid out

```
index.md                 the front page
toc.yml                  the top navigation of the website
manual/
  scripting/             guides: how scripting works, one topic per page
  components/            reference: one page per built-in component
tools/
  verify-examples.cs     compiles every code example against the real engine
docfx.json               turns all of this into a website (see below)
```

Everything is plain Markdown, so it reads fine right here on GitHub, and the same files build the website.

## Every example compiles

Each `csharp` code block in `manual/` is a complete script, compiled against the real `Mantra.Engine` by
`tools/verify-examples.cs`. Clone the Mantra repositories side by side (the layout Mantra itself builds from):

```
Projects/
    Mantra/
    Mantra.Graphics/
    Mantra.UI/
    Mantra.Docs/
```

then, from `Mantra.Docs`, with the .NET 10 SDK and `glslc` installed (as for building Mantra):

```
dotnet run tools/verify-examples.cs
```

It prints `OK` or each error at its page and line (`manual/components/light.md(42,9): error CS0117 ...`). Run it
after editing a page, and after changing the engine's API to find the pages that need updating.

A block that is only a piece of code (a line or two to show a call, not a whole script) goes right under an
`<!-- fragment -->` comment, and the checker skips it.

## The website

The site is built with [DocFX](https://dotnet.github.io/docfx/), the .NET documentation generator, which reads these
Markdown files as they are and can also generate API pages from the engine's `///` comments.

```
dotnet tool install -g docfx
docfx docfx.json --serve
```

then open http://localhost:8080. `docfx docfx.json` alone writes the site to `_site/`.

The published manual is at https://reigncollective.github.io/Mantra.Docs/. The `Docs site` workflow
(`.github/workflows/pages.yml`) builds it on every pull request and publishes it on every merge to `main`. It does not
run the example checker, since that needs the engine repositories; run that locally.

## Writing a page

- One component per page in `manual/components/`, one topic per page in `manual/scripting/`; add new pages to the
  folder's `toc.yml`.
- A component page has: what it does, a properties table (name, type, default, what it does), its methods and
  messages, notes, and at least one full example.
- Examples are whole scripts (`using` lines, then a class deriving from `Component`), short, commented, and doing
  something you would actually want in a game.
- Check every claim against the engine's code, then run the checker.
