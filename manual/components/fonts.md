# Fonts

[Text](ui.md#text) and [Mesh Text](mesh-text.md) draw any font file in your project's Assets folder. Drop a font file
in, then pick it in the component's **Font** slot. With no font picked, text uses the built-in font (Ubuntu).

| File | What it is |
| --- | --- |
| `.ttf` | A TrueType font. |
| `.otf` | An OpenType font, with TrueType or PostScript (CFF) outlines. |
| `.ttc`, `.otc` | A collection: several fonts in one file, such as the weights of a family. Pick which one with **Face**. |

WOFF and WOFF2 web fonts are not read: convert them to .ttf or .otf first.

## Symbols and missing characters

When a font has no glyph for a character, text draws it with the engine's fallback fonts instead of showing an empty
box. They are tried in this order:

1. **Ubuntu**, the built-in font (skipped when it is the font being used), for Latin, Greek and Cyrillic letters and
   common punctuation that your own font may lack.
2. **Noto Sans Symbols 2**, for symbols: stars `★ ☆`, shapes `● ○ ◆ ▲ ▼ ■ □`, check marks and crosses `✓ ✗`, card
   suits `♠ ♥ ♦ ♣`, weather and media symbols `☀ ☂ ⏵ ⏸`, and keyboard keys `⌘ ⇧ ⏎`.
3. **DejaVu Sans**, for most of what is left: arrows `← → ↑ ↓`, box drawing `─ │ ┼ █`, math symbols, music notes
   `♪ ♫` and many more alphabets.

So `"Score ★★☆"` or `"✓ Done"` just works, in any font. A fallback character has the same size, color, outline,
shadow, glow, bold and italic as the text around it; the fallback is made with your font's **Detail** and **Effect
Spread**, so outlines and glows match. Line height and spacing always come from your font. Each fallback font's design
sets how big its symbols look: Noto Sans Symbols 2 draws stars and check marks about as tall as lowercase letters, and
box drawing characters fill the whole line so that they join up.

A character none of the fonts has, such as most emoji, shows the missing-character box of your font. Color emoji are
not drawn. Characters drawn by a fallback are made in the background like any other, and a character in your font's
**Characters** preload setting is made by the fallback that draws it, ahead of time.

The fallback fonts ship inside the engine, unmodified, and their licenses travel with every game build (see
[Licenses](../editor/building.md#licenses)). The editor uses the same fallback fonts for its own text, so symbols in
object names, logs and fields show too.

## Import settings

Select a font file in the Assets panel to see its import settings in the Properties panel. They are saved in the font's
`.meta` file beside it, so they travel with the font when you share the project. A change shows straight away in
every Text and Mesh Text that uses the font, and can be undone with **Edit > Undo**.

| Setting | Default | What it does |
| --- | --- | --- |
| Face | `0` | Which font of a collection to use, counted from 0. Only shown for .ttc and .otc files. |
| Detail | Medium (48 px per em) | How finely each character is stored: Low (32), Medium (48), High (64) or Very High (96) atlas pixels per em. More keeps thin strokes, sharp corners and small details crisp when text is very large, and uses more memory. Medium suits most fonts. |
| Effect Spread | `0.25` | How far outlines, shadows and glows can reach from the letters, as a fraction of the font size. An outline can be up to half of it wide. Raise it for very thick outlines or wide glows; it costs a little detail at the same Detail setting. |
| Preload | Basic Latin (ASCII) | Characters made as soon as the font loads, in the background, so text never waits for them: None, Basic Latin (the letters, digits and punctuation of English) or Latin-1 (adds accented letters such as é, ñ and ü). |
| Characters | empty | More characters to make when the font loads: symbols or a language's letters your game shows, such as `€£¥` or `αβγ`. |

Every other character is still made the first time text draws it, in the background (about 10 ms each), and shows up a
frame or two later. Preloading the characters your game shows keeps that from happening while someone plays.

## The font cache

Making a character takes a moment, so made characters are kept on disk in the project's `Library/FontCache` folder and
loaded from there the next time the font is used, instead of being made again. The cache follows the font file and its
import settings: change either and the font's characters are made afresh. The Library folder is local to your computer
and can be deleted at any time; the cache is rebuilt as text is drawn.

## From scripts

`FontImportSettings` reads and writes a font's import settings, and `Fonts` loads a font again or counts the fonts in a
collection:

```csharp
using Mantra.Engine;

public static class FontTools
{
    // Make the euro and pound signs ahead of time in every font file given.
    public static void PreloadCurrency(params string[] fontPaths)
    {
        foreach (string path in fontPaths)
        {
            FontImportSettings settings = FontImportSettings.Read(path);
            settings.PreloadCharacters += "€£";
            settings.Write(path);   // saves the .meta file; text using the font picks the change up
        }
    }

    public static string Describe(string path) =>
        Fonts.CountFaces(path) switch
        {
            0 => "not a font",
            1 => "one font",
            int n => $"a collection of {n} fonts",
        };
}
```
