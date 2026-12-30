# A look of your own

How a control works is the same in every application. How it looks is a list of
values: colours, letters, corners, heights, room, edges, movement, and the mark that says
how far something is. A look is one style sheet that gives those values.

```css
/* look.css, linked after cn-ui.css and cn-shell.css */
:root {
    --cn-accent: #a8431f;
    --cn-corner-s: 2px;
    --cn-corner: 3px;
    --cn-font-title: Georgia, serif;
}
```

- A look names only what is different. Every value has a default, which is how the
  controls look without a look.
- The gallery lists every value, with what it is for and its default:
  [A look of your own](https://yveslaurentcreton.github.io/CretNet/#look). Choose *A bakery*
  at the top of any page to see all controls in the look of an invented customer. Its file,
  [`look-bakery.css`](https://github.com/yveslaurentcreton/CretNet/blob/main/src/CretNet.Platform.Blazor.Ui.Sample/wwwroot/look-bakery.css),
  is a good start for another one.
- One name can stand for several sizes of today. `--cn-size-s`, for example, is every small
  text, which is 11 to 12.5 pixels without a look. A look that sets it makes them all the same.

## Day and night

Without a look, the controls follow the device or the choice in `data-cn-theme` on the
root element. A look has to do that too, in one of two ways:

- Give every colour twice in one line, `light-dark(#fff, #1c1410)`, and set
  `color-scheme: light dark`. For a choice of the user, add
  `:root[data-cn-theme="light"] { color-scheme: light; }` and the same for `dark`.
- Or repeat the list for the night, as `cn-ui.css` does for its own colours. This also
  works in browsers from before 2024.

## The accent colour

By default a user may choose the accent colour, and `cn-theme.js` works out its two shades.
That choice wins over a style sheet. When your look decides the accent, say so at
registration. Nobody can then choose another:

```csharp
builder.Services.AddCretNetBlazorUi(CnThemeService.AccentOfLook);
```

## Icons in the colour of their area

Soft icons (`CnIconStyle.Soft`) have one colour, of the part of the application they belong to.
Say once which kind belongs where, and let the look give the colours:

```razor
<CnIconScope Appearance="new(CnIconStyle.Soft)" Areas="Areas">

private static readonly CnIconAreas Areas = new(new Dictionary<CnIconKind, string>
{
    [CnIconKind.People] = "sales",
    [CnIconKind.Boxes] = "stock",
});
```

```css
:root {
    --cn-area-sales: light-dark(#3b76cc, #8ab4f3);
    --cn-area-stock: light-dark(#96704a, #cfa679);
}
```

The names of the areas are yours. An icon without an area is grey. `Tile` on `CnIcon` puts it on a
tile in a light shade of its colour, as `CnPageTitle` does.

## The mark

`CnMark` shows how far something is, from 0 to 1. `CnBadge`, `CnStatusOption` and
`CnFlowStep` have a `Done` that shows the same mark. Give it another shape with `--cn-mark`: a
picture of which only the outline counts, with its size in `--cn-mark-w` and `--cn-mark-h`.
It fills up from left to right, in `--cn-accent` over `--cn-wait`. `CnToastHost` and `CnFlowRail`
show it too when `Marks` is on. The tick in a checkbox has a shape of its own, `--cn-tick`, which can
be the same picture.

## In the library itself

A control never has a colour, a letter, a corner or a shadow of its own. It reads a value,
with today's look as the default:

```css
.cn-example { border-radius: var(--cn-corner-s, 6px); font-size: var(--cn-size, 13px); }
```

Use a value from the list in `LookValues` of the sample project. When none fits, add one there,
with its meaning in both languages. The component tests fail when a control has a fixed
colour, letter or corner, when a value is missing from the list and when a look names one that
does not exist.
