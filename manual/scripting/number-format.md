# Big numbers and units

`NumberFormat` turns numbers into short text for scores, money, counters and stats: `1234` as "1.23K", 4.5 billion as
"4.50B", and 2,500 kg as "2.50 t". Incremental, strategy and management games need it everywhere.

<!-- fragment -->
```csharp
NumberFormat.Short(1234567);                          // "1.23M"
NumberFormat.Scientific(4.5e12);                      // "4.50e12"
NumberFormat.WithUnits(4.2e6, UnitLadder.Mass);       // "4.20 kt" (the number is in kilograms)
```

Every method takes a number of **significant digits**, 3 by default: 1.23K, 12.3K, 123K, so the text keeps the same
width as the number grows. Rounding can carry a number into the next step: 999,999 is "1.00M", not "1000K". Numbers
below the first step show as they are, without trailing zeros ("999", "12.5", "0.25"). The text always uses "." for
decimals, whatever the player's language.

## The functions

| Function | Description |
| --- | --- |
| `Short(value, significantDigits = 3, trimZeros = false)` | A suffix for each factor of 1,000: K, M, B, T, Qa, Qi, Sx, Sp, Oc, No, Dc (up to 1e33). Past that, scientific. `trimZeros` turns "1.00K" into "1K" and "1.50K" into "1.5K". `NumberFormat.Suffixes` lists the suffixes. |
| `Scientific(value, decimals = 2, always = false)` | "4.50e12", "-1.23e-5". Numbers between -1,000 and 1,000 show as they are unless `always`. |
| `WithUnits(value, ladder, significantDigits = 3, trimZeros = false)` | The number in the largest unit of the ladder it reaches: "250 g", "5 kg", "2.50 t". Units above the ladder's base unit show exactly that many digits. Past the last unit it keeps growing in it, and turns scientific from 1e15 ("1.20e18 Gt"). |

`NaN` and infinities show as "NaN", "∞" and "-∞".

## Unit ladders

A `UnitLadder` is a list of units with their sizes in the base unit (the unit the numbers are given in). Built in:

| Ladder | Base unit | Units |
| --- | --- | --- |
| `UnitLadder.Mass` | kilograms | g, kg, t, kt, Mt, Gt |
| `UnitLadder.Length` | meters | mm, cm, m, km |
| `UnitLadder.Time` | seconds | ms, s, min, h, d, y (365 days) |
| `UnitLadder.Bytes` | bytes | B, KB, MB, GB, TB, PB (steps of 1,024) |
| `UnitLadder.Metric("W")` | the unit given | W, kW, MW, GW, TW, PW, EW, ZW, YW |

Make your own with the units' names and sizes, in any order. `Separator` is what goes between the number and the
unit (a space by default):

<!-- fragment -->
```csharp
static readonly UnitLadder Energy = new(("J", 1), ("kJ", 1e3), ("MJ", 1e6), ("GJ", 1e9));
static readonly UnitLadder Coins = new(("c", 1), ("bag", 100), ("chest", 10_000)) { Separator = "" };   // "12.5bag"
```

## Example

A money counter that shows the player's coins and how much they earn a second:

```csharp
using Mantra.Engine;

public class MoneyCounter : Component
{
    public Text? Label;

    private double _coins;
    private double _perSecond = 1250;

    protected override void Update()
    {
        _coins += _perSecond * Time.DeltaTime;
        if (Label is not null)
            Label.Value = $"{NumberFormat.Short(_coins)} coins ({NumberFormat.Short(_perSecond)}/s)";   // "12.3M coins (1.25K/s)"
    }
}
```
