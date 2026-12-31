# Shared Cn controls

## Ownership

CretNet.Platform.Blazor.Ui owns all reusable controls, their English/Dutch
resources and generic interaction. Hosts own business resources, routes,
API transports, profile persistence and domain-specific composition.
The controls reference neither a host nor FluentUI. Resource-backed defaults
can be overridden by explicitly supplied host labels. New resource keys need
both translations and a strongly typed CnLabels accessor.

## Looks

A control owns how it works; a host owns how it looks, with a list of values that every
control reads. See [A look of your own](cn-look.md). A colour, a letter, a corner or a shadow
that is written out in the style sheet of a control fails the component tests.

`CnMark` shows how far something is, from 0 to 1, as a mark that fills up. `CnBadge.Done`,
`CnStatusOption.Done` and `CnFlowStep.Done` (with `CnFlowRail.Marks`) show the same mark. The
words beside it say it too; without words, give `Label` to a screen reader.

The style sheets hold the styles of the controls and of a few patterns that hosts build
from them, such as chips, a form grid and an address row. The styles of a single screen
belong in the host that has the screen.

## Numeric input

Nullable values distinguish an empty field from zero. Parsing and precision are
separate per-control policies; hosts must choose explicitly for ambiguous
separators. Required model properties can use explicit nullable-to-required
binding conversions while optional properties bind directly. Do not change
business nullability merely to make a component compile.

`CnNumberField`, `CnCurrencyField` and `CnPercentField` all expose
`decimal? Value` and `EventCallback<decimal?> ValueChanged`:

| `ParsingMode` | Meaning of `1.234` | Use |
|---|---|---|
| `Flexible` | 1234 | Existing currency/grouping convention; default for number/currency |
| `Decimal` | 1.234 | Quantities and percentages; either single separator is decimal |
| `Culture` | CurrentCulture decides | Inputs with a strict locale convention |

With both separators, Flexible/Decimal use the rightmost as the decimal
separator. Decimal rejects repeated identical separators and displays without
grouping so editable text retains its meaning. Blank/unreadable input gives null.
Number `MaxDecimals` controls display precision independently of parsing; `Min`
and `Max` clamp committed values. Percent defaults to Decimal mode.

```razor
<CnNumberField @bind-Value="optionalQuantity"
               ParsingMode="CnNumberParsingMode.Decimal" MaxDecimals="4" />
<CnCurrencyField Value="requiredAmount"
                 ValueChanged="value => requiredAmount = value ?? 0m" />
```

Here `optionalQuantity` is `decimal?` and `requiredAmount` is `decimal`. Only
choose zero as the required-field fallback where the host's domain permits it;
use a nullable form draft with validation when a blank must remain visible.

`Unit` puts a suffix inside a number or currency field ("dagen", "/u", "%").
The input keeps room for the whole unit: the field passes the unit's length as
`--cn-unit-chars` and the right padding grows with it (never below the former
30px), so a word unit no longer runs into the digits. Hosts need no width or
padding overrides for it.

## Compact fields

`Compact` on `CnTextField`, `CnNumberField`, `CnCurrencyField`,
`CnPercentField`, `CnQuantityField` and `CnDateField` is the dense variant for a dialog's header
row ("Ontvangen op [date]") and the cells of its line list: the label sits
before the field in the secondary colour, the input is 26px high with 13px
text, and the date field's icon and clear button shrink with it. It combines
with `Subtle` (borderless until hover or focus). Parsing, nullability and
keyboard behaviour do not change, and without `Compact` a field looks exactly
as before. The wrapper carries `cn-field--compact`; width stays with the host's
layout, as for every field.

```razor
<CnDateField Label="Ontvangen op" @bind-Value="receivedOn" Compact />
<CnCurrencyField AriaLabel="Prijs" @bind-Value="price" Compact Subtle />
<CnNumberField Label="Betaaltermijn" Unit="dagen" @bind-Value="days" Compact />
```

`CnMarkdownEditor` has its own, older `Compact` (a minimal toolbar); it is not
this field variant.

## Quantity with a unit

`CnQuantityField<TUnit>` is one field holding a number and a small unit
dropdown, "[ 15 | minuten ▾ ]". `Value`/`ValueChanged` (`decimal?`) is the
quantity, read and shown like `CnNumberField` with `ParsingMode` Decimal and
`MaxDecimals` 4 by default (`Min`/`Max` clamp, empty stays null).
`Unit`/`UnitChanged` (`TUnit?`) is the unit, chosen from `Units` and worded
by `UnitText(unit, quantity)` so a host can say "1 minuut" but "15 minuten".
`TUnit` is the host's own type (enum, record, `readonly record struct`); a
struct's default counts as no unit, so use `TUnit="Unit?"` when that default
is a real unit. A unit that is set but missing from `Units` is still offered
and selected. `UnitDisabled` locks only the unit; `Disabled`/`ReadOnly` lock
both. `For` validates the quantity, `Id` and `AriaLabel` go on the number,
and `UnitAriaLabel` (resource "Unit"/"Eenheid") names the select. Tab goes
from the number to the unit. Classes: `.cn-quantity`, `.cn-quantity-frame`
(the `.cn-input` frame, lit on `:focus-within`), `.cn-quantity-input`,
`.cn-quantity-unit`, `--disabled`/`--readonly` on the frame.

```razor
<CnQuantityField TUnit="DurationUnit" Label="Duur" Units="units"
                 UnitText="(unit, quantity) => unit.Text(quantity)" Min="0"
                 @bind-Value="line.Quantity" @bind-Unit="line.Unit" Compact />
```

## Lifted behavior

These controls started in a host and live here now: `CnCard`, `CnCheckbox`, `CnFlowRail`,
`CnMessageBar`, `CnPercentField`, `CnRichTextBox`, `CnStat` and `CnStatStrip`,
with their enums, models, drag ordering helper and `CnRichTextEditor` engine.
`CnDataGrid.RowDetail` and `RowExpanded` provide optional detail rows while
retaining ordered, removable columns. Hosts still own loading and expansion state.

`CnAvatarSource` implements shared photo caching, request coalescing, invalidation
and change notifications. Derive a scoped host provider and implement
`LoadPartyAvatarUrlAsync`; call `SetPartyAvatarUrl` after a successful upload.
Register that same instance as `ICnAvatarSource`. URLs/data URLs and missing photos
are supported; failed transports can retry. `CnAvatar` ignores stale lookups after
a photo update or party change. `CnAvatarImage.ReadPngAsync` also owns configurable browser-side PNG resizing
and bounded reading (defaults: 256px, 512 KiB). One host can supply
its own photo API and another can resolve Microsoft 365 photos, without changing the control.

Date/time mask, completion, keyboard navigation and popup placement continue to
come from the existing `CnDateField`/`CnTimeField` family. A host that binds `DateOnly?`
adapts it at its form boundary. Calendar chrome now uses the library resources.

## Icons, menus and other details

### Configurable icon appearance

`CnIcon` retains its original outline rendering when no appearance is supplied.
`CnIconScope Appearance="..."` opts a subtree into a coloured style; an
individual `CnIcon.Appearance` overrides that scope. A coloured `CnIconStyle`
combines two axes, exposed as `Family()` (`CnIconFamily`: Natural, Porcelain,
Line) and `ColorMode()` (`CnIconColorMode`: Own, Category), and composed with
`CnIconStyleExtensions.Compose`, `WithFamily` and `WithColorMode`:

| Family | Own colours | Per category |
|--------|-------------|--------------|
| Natural (dimensional artwork, 48 grid) | `Natural` | `Category` |
| Porcelain (white porcelain body, one accent, 24 grid) | `Porcelain` | `PorcelainCategory` |
| Line (1.3 round strokes, 24 grid) | `Line` | `LineCategory` |

A fourth family, Soft (`Soft`: lines with a light fill, 24 grid), takes the colour of the part of the
application an icon belongs to. The host names the parts with `CnIconScope.Areas` and the look gives
their colours: see [Icons in the colour of their area](cn-look.md#icons-in-the-colour-of-their-area).
`CnIcon.Tile` puts a soft icon on a tile, as `CnPageTitle` does.

Enum values are appended, so persisted names and numbers (`Outline` 0, `Natural`
1, `Category` 2) keep their meaning. Porcelain fills the body with a white
gradient and a thin outline mixed from the accent (45%) and grey, paints details
grey and the accent in the icon's own Natural colour or its category colour
(closed accents with a 22% tint). Line strokes the same geometry in
`currentColor` (own) or the category colour lightened 18% (per category); depth
has no effect on it. `CnIconAppearance` also carries Normal/Quiet intensity
(`.cn-icon--quiet`), subtle depth (`.cn-icon--flat` removes gradient and shadow)
and sidebar sizes 18/20/22/26 px. Immutable replacement updates existing
descendants, including buttons and hosted dialogs. Scope a dialog host together
with the calling app.

The shared kinds cover the accepted 71 navigation/action proposals; five
identical symbols are reused. Existing enum values remain stable; additional
object silhouettes are appended: `Assistant` (68), then the assistant panel's
`History`, `Compose`, `Shield`, `ChevronDown` and the view modes `LayoutNarrow`,
`LayoutHalf`, `LayoutFull` and `LayoutWindow` (69-76). In the view modes the
accent is the assistant's part, in its violet; their 16 px outline is the drawn
geometry with the accent's closed shapes shaded. Natural geometry and paint
live in `CnIconArtwork.Natural.cs` and `CnIconArtwork.Category.cs`. Porcelain
and Line render from one geometry table, `CnIconArtwork.Parts.cs` (per kind:
body, detail, accent on a 24 grid, plus its own and category colour), through
`CnIconArtwork.Drawn.cs`. Each component uses a stable, unique prefix for its
gradient/filter IDs. No runtime JavaScript, external images or network access is
needed to render an icon.

`CnIconSettings` provides resource-backed style (Natural, Porcelain, Line),
colour (own, per category), intensity, size and depth controls; depth is
disabled for Line. Hosts own persistence and identity, and use `ValueChanged` to replace
the scoped appearance. `--cn-nav-icon-size` only sizes navigation icons; other
contexts retain their allocated sizes. Scope wrappers use `display: contents`.

#### Entity and action roles

`CnIconRole.Entity` identifies objects, destinations, search results and timeline
records. `CnIconRole.Action` covers buttons and system controls, and is the default
role of a standalone icon. The role describes its placement, not its shape: the
same document symbol can identify an entity or appear on an action button.
Hosts retain their own entity-to-symbol registry. Shared `CnIconKind` names describe
generic objects and operations; their existing names and numeric values stay stable.

Supply `CnIconScope.ActionAppearance` to opt into independent action rendering:

```razor
<CnIconScope Appearance="entityIcons" ActionAppearance="actionIcons">
    <CnIcon Kind="CnIconKind.FolderPlan" Role="CnIconRole.Entity" />
    <CnButton Icon="CnIconKind.Edit" Label="Edit" />
</CnIconScope>
```

`CnActionIconAppearance` provides `Style`, `Depth` and `DestructiveColor`.
`CnActionIconStyle.Monochrome` uses foreground outlines; `Functional` adds semantic
colours; `Colored` uses coloured object surfaces; `Natural` uses material artwork.
Depth applies only to the last two styles. Entity intensity and navigation size
never alter action icons. Destructive colour changes the actual Delete artwork,
including red versus steel material in coloured styles. Status/error symbols retain
their semantic meaning; explicit button roles still control the button's own colour.

`CnIconSettings.ActionValue`/`ActionValueChanged` adds a second, translated group
with four style previews, depth and destructive colour. Leaving it null retains the
original settings layout. Hosts persist both values per their own account model;
the recommended new action default is monochrome, no depth and destructive red.

Leaving `ActionAppearance` null retains the original single-appearance contract,
including outline rendering without any scope. `CnPageTitle.Icon` uses Entity;
`CnButton` assigns Action to its leading, trailing and composed icons. Individual
`CnIcon.Appearance` overrides remain strongest, followed by the button override
(including Accent foreground contrast), role preferences and the legacy scope.
This remains one shared renderer; there are no per-page alignment or colour fixes.

`CnButton` chooses foreground outline icons for the Accent role so they inherit
the button text colour on a solid accent background. This applies to `Icon`,
`IconEnd` and icons composed through `ChildContent`; Quiet/depth preferences do
not weaken the foreground variant. Neutral, Subtle and Danger buttons follow
scoped action preferences when supplied, or the legacy appearance otherwise.
`IconAppearance` provides an explicit per-button
override, while an individual `CnIcon.Appearance` remains the most specific
override. Role and appearance changes update existing button icons immediately.
The Add symbol uses a slim, rounded cross in all styles; coloured variants keep
a restrained gradient and optional depth instead of a filled block.
Beside a button label, all icons receive the same 1px downward optical correction
to align with the shell font's visible lettering. This rule covers every button
role and icon appearance, including leading/trailing icons. Icon-only buttons
keep geometric centering. The correction belongs to shared button composition;
there are no symbol-specific offsets or application-level exceptions.

This extension is source-verified before publication. Consumers must adopt the
owner-approved published package and pass their NuGet gate before merge.

### Menu groups

`CnNavGroup` is a group of the menu that folds: `Label`, `Icon`, `Open`/`OpenChanged`, `Current` (the
present page is in it; a closed group then stands out itself) and `ChildContent`, the links with
`cn-nav-item`. The host decides which groups are open. In a rail (`.cn-shell.rail`) only the icon shows,
and the places open beside it until one picks a place, clicks elsewhere or presses Escape.

```razor
<CnNavGroup Label="Sales" Icon="CnIconKind.Bag" @bind-Open="salesOpen" Current="inSales">
    <a class="cn-nav-item" href="customers"><CnIcon Kind="CnIconKind.People" Role="CnIconRole.Entity" /><span class="cn-nav-label">Customers</span></a>
</CnNavGroup>
```

### A box for a group of boxes

`CnCheckbox.Partly` shows half a tick: some of what the box stands for is chosen. A screen reader hears
"mixed". A click chooses everything.

### Action menu, accordion and destructive confirmation

`CnActionMenu` (namespace `CretNet.Platform.Blazor.Ui.Components`): `Label` (default
resource `More`), `Icon` (default `CnIconKind.More`), `Role`, `IconOnly`, `Disabled`,
`AlignStart`, `CloseLabel`, `Class`, `ChildContent`. Children: `CnActionMenuItem`
(`Label`, `Icon`, `OnClick`, `Danger`, `Disabled`, `DisabledReason`, `Loading`) and
`CnActionMenuSeparator`. Closes on outside click, Escape, Tab and after a choice;
arrows/Home/End move focus. Disabled items stay focusable with `aria-disabled`.
The list aligns right under the trigger (`AlignStart` for a trigger near the left edge).
While open, `CnActionMenu.razor.js` lifts the backdrop and the list into the browser's top
layer (`popover="manual"`) and pins the list with fixed coordinates from the trigger, so a
scrolling ancestor (a grid, document lines, a dialog body) never clips or covers it; it flips
above the trigger when there is more room there, shifts inward at the viewport edge, caps its
height to the room it has and follows the trigger on scroll and resize. Without script it keeps
its absolute position under the trigger.
Classes: `.cn-action-menu`, `__list`, `__item`, `__item--danger`, `__reason`, `__separator`.

```razor
<CnActionMenu>
    <CnActionMenuItem Label="Archive" Icon="CnIconKind.Archive" Disabled DisabledReason="Open orders" />
    <CnActionMenuSeparator />
    <CnActionMenuItem Label="Delete" Icon="CnIconKind.Delete" Danger OnClick="DeleteAsync" />
</CnActionMenu>
```

`CnAccordion` (`ExpandAllAsync()`, `CollapseAllAsync()`, `Class`) contains
`CnAccordionItem` (`Title`, `Count`, `Open`/`OpenChanged`, `Dimmed`, `Class`,
`ChildContent`). `Open` works bound or as an initial value; content renders only
while open. Header: `aria-expanded`/`aria-controls`; the chevron transition honours
`prefers-reduced-motion`. Classes: `.cn-accordion`, `__item`, `__header`, `__count`, `__panel`.

`CnConfirmDialog.Destructive` and `ConfirmAsync(..., destructive: true)` render the
yes button as `CnButtonRole.Danger` plus `.cn-btn--solid` (solid `--cn-danger`,
text `--cn-danger-ink`). The plain danger role remains a quiet text button.
`CnButton` accepts extra attributes and exposes `FocusAsync()`. `CnIconKind` appends
`More`, `Link` and `Assistant`, with outline, Natural, Category, Porcelain and Line
artwork.

### View switch and grid item templates

`CnViewSwitch<TValue>`: `Value`/`ValueChanged` (`@bind-Value`), `Options`,
`OptionText`, `AriaLabel` (default resource `View`), `ControlsId` (aria-controls),
`Class`. An ARIA tablist with roving tabindex; arrows (wrapping), Home and End
select and focus. Classes: `.cn-view-switch`, `__option`, `__option--active`.

`CnDataGrid.ItemsTemplate` (`RenderFragment<IReadOnlyList<TItem>>?`) replaces the
table with a host presentation of the current page. Toolbar, search, sort state,
paging footer and provider are unchanged; declared columns are not rendered. With
no items after loading, `EmptyText` renders in `div.cn-grid-empty`. `ReloadAsync()`
re-queries the current page, `ResetAsync()` returns to page 1.

The toolbar is the grid's own: the search field (`ShowSearch`, on by default,
debounced, server-side through the provider's `CnGridRequest.Search`) and
`FilterContent` for filter pills (`cn-chip-row`). `ToolbarActions` render as one
group (`div.cn-grid-actions`, right-aligned, never split when the toolbar wraps),
so an add button and its Meer menu stay side by side. A list the host already holds
uses the same toolbar through `CnGridPage.From(items, request, matches)`: it
filters with `matches(item, search)` when there is a search (trimmed), pages and
counts the hits; `CnGridPage.Matches(search, texts…)` is a case-insensitive
contains over any of the texts. Call `ReloadAsync()` after the host's list
changes.

The styles of the screens of one host moved to that host, and those that no screen used any
more are gone; the generic `.cn-num` stays here.

### Timeline lanes, segments and groups

`CnTimelineRow` adds `Lanes` (`IReadOnlyList<CnTimelineLane>?`), `IsGroup` and `Key`.
`CnTimelineLane`: `Label` (short tag such as "A"/"V"), `Thin` (lower; not with a text in it), `Segments`.
`CnTimelineSegment`: `From`/`To` (inclusive `DateOnly`), `Tone`
(`CnTimelineSegmentTone`: Billed, Concept, Due, Later, Uncovered, Purchase, Neutral, Warn),
`Title` (tooltip and accessible name; date range fallback), `Text` (a short text inside
the segment, cut with an ellipsis — e.g. a price per period), `OpenStart`/`OpenEnd`
(no start/end: pass `DateOnly.MinValue`/`MaxValue`; that edge is dotted instead of cut
flat) and `Key`. `CnTimeline` adds
`OnRowClick` (`EventCallback<CnTimelineRow>`), `OnSegmentClick`
(`EventCallback<CnTimelineSegmentClick>` with `Row`, `Lane`, `Segment`) and `SelectedKey`.
Rows without lanes, group or row click keep their original flat cells and single bar.
Other rows are subgrid `.cn-gantt-row` (`--group`, `--lanes`, `--click`, `--selected`).
Only delegates make things clickable: rows get a label button, segments become buttons
whose click does not also raise the row click. Segments have 2px gaps and are cut flat
(`--cut-l`/`--cut-r`) past the axis. Classes: `.cn-gantt-lane`, `.cn-gantt-lane-tag`,
`.cn-gantt-seg--billed|concept|due|later|uncovered|purchase|neutral|warn|thin|text|open-l|open-r|selected`.
January shows the year (`.cn-gantt-mo--year`); even months (`--alt`) hide on a narrow
axis. Gridlines follow `--cn-gantt-months`. The label column is sticky;
`--cn-gantt-bg` matches a non-card surface. Hover transitions honour reduced motion.
`ShowValue="false"` drops both figure columns (`.cn-gantt--novalue`).

### Timeline scrolling through time

`Scrollable` (default false, which renders exactly the classic timeline) wraps the grid
in `.cn-gantt-frame` with a `CnTimelineNavigator` (`.cn-gantt-tools`: the months in
view as `.cn-gantt-range`, ‹ Earlier/Eerder, Today/Vandaag, › Later and a
`CnViewSwitch` zoom 6 months · 1 year · 3 years · All) above a focusable
`.cn-gantt-scroll`. The axis runs from the first of `From`'s month to the last of
`To`'s; every month gets the same width, the visible track divided by
`VisibleMonths` (default 12, 0 = the whole axis without scrolling), all in CSS
(`--cn-gantt-visible`, `container-type: inline-size`), and dates are placed within
their month. Every row is a subgrid row; the name column sticks left and the figure
columns (`.cn-gantt-n--v1|v2`) stick right. The axis has a year row whose label sticks
beside the name column (`.cn-gantt-yr`) and names every month, thinning the labels
as more months share the view (`--labels-half|quarter|year`). `CnTimeline.razor.js`
starts with today a third from the left, pans by mouse/pen drag (touch scrolls
natively; the click that ends a drag is swallowed), moves a month with ←/→ and to
the ends with Home/End, keeps the middle day in place when the track changes width,
marks `data-more-l`/`data-more-r` for the edge shadows and reports the view back.
`ZoomStorageKey` remembers the zoom per kind of timeline in `localStorage`
(`cn-timeline-zoom:<key>`; failures are ignored); the position is never remembered.
On a phone the name column narrows, only the first figure column stays.
`CnTimelineAxis.Extent(dates, today)` gives the owner's extent rule: back to the
first date (at least four months before today), forward to a year past today or past
the last date, whichever is later.

### Rich text (Markdown editor and hardened HTML editor)

`CnMarkdownEditor` (textarea, toolbar, palette colours, write/preview/split,
HTML paste converted to Markdown) and the hardened `CnRichTextEditor` share
the palette and the UI-free pipeline in the `CretNet` package
(`CretNet.RichText`: `CnMarkdown`, `CnMarkdownPalette`, `CnHtmlToMarkdown`,
`CnRichTextSanitizer`). The UI package now references that core package
(Markdig and AngleSharp come along, also in WASM bundles). See
[Rich text and Markdown](cn-rich-text.md).

### Standalone page titles

`CnPageTitle` leaves 16 px below its visible heading so following grid search
toolbars or forms do not touch it. Hosts can override `--cn-page-title-spacing`
when their layout supplies spacing. `Hide` adds no heading or spacing; composed
headers using `.cn-page-title` keep their own layout.

The optional `Icon` parameter adds a decorative 28 px `CnIcon`, inheriting the
host's appearance scope. The same `.cn-page-title--with-icon` class can be used
on a composed heading containing a `CnIcon` and a text `span`. It retains a
10 px gap and allows long names to wrap. `Hide` still omits the entire heading;
icons never enter the document title or breadcrumb text.

### Help links to a manual

`CnHelpLink` is the small, quiet "?" a host places next to a section title.
It opens `Href` (the host builds it: base path, language, `#anchor`) in a new
tab, with "More in the manual" / "Meer in de handleiding" as its tooltip and
accessible name unless `Title` says otherwise. It draws
`CnIconKind.QuestionCircle` in the quiet line style by default; pass
`Appearance` to follow another style. Screens stay to the point: the
explanation belongs in the host's manual, not in hint text on the screen.

`CnIconKind.QuestionCircle` and `CnIconKind.SignOut` exist in every icon
style; a manual entry uses the existing `CnIconKind.BookOpen`.
`CnIconKind.Eye` and `CnIconKind.EyeOff` (the eye struck through) serve a
host's switch that hides amounts on screen.

### Field widths

Date, time, date-time and date-range borders fill the width allocated to their
outer field, like other Cn inputs. The masked text keeps its readable intrinsic
width. Hosts control layout through their grid/flex container or the field's
`Style`/`Class`; an explicit `Style="width:240px"` applies to the whole control.
Inline flex toolbars keep natural compact sizing. For a compact field in block
flow, use `Style="width:fit-content"`. Clearing a value must not shrink a field
whose host allocated a fixed/grid width.

### The gallery

The gallery explains every control, in Dutch and in English. An overview leads to a
page for each of them, with its own address: what it is for, an example, what it can
do and its options. A click on a line of what it can do shows it in the example. The
gallery exists twice.

- With live controls, on <https://yveslaurentcreton.github.io/CretNet/>. A click on
  such a line does the steps to the real control. It is the sample project in Blazor
  WebAssembly: static files, no server. The workflow *Gallery online* renews it for
  every change on `main`. The controls speak Dutch and write numbers and dates as in
  Belgium; add `?culture=en-GB` to the address for another culture.
- As one HTML file without Blazor,
  [`docs/gallery.html`](https://github.com/yveslaurentcreton/CretNet/blob/main/docs/gallery.html).
  It shows the real control after the same steps, stored when the file was made. Only
  the clock of a time field really works there: nobody can store every time a person
  may point out.

On your own machine, with the changes you are making:

```sh
dotnet run --project src/CretNet.Platform.Blazor.Ui.Sample   # http://localhost:5199
```

The options come from the code: the name, the type, the default and the
documentation comment of every `[Parameter]`. The same comments show in the
editor of whoever uses the package.

### The static catalogue

[`docs/control-catalogue.html`](https://github.com/yveslaurentcreton/CretNet/blob/main/docs/control-catalogue.html)
holds only the markup and the styles of every control, with what opens on a click
beside it. Design mocks start from it, so a mock shows the controls that exist
instead of drawing them again.

- Copy the file, keep its style blocks and take the markup of a control from its
  section. The id of a section is the name of the control in lower case, for
  example `cndatagrid`.
- The script at the end makes the clock of a time field work. Keep it in a mock
  that has one.
- To improve a control, change the control, not a copy of it.

### Keeping both pages current

Whoever adds or changes a control updates its entry in the same change:

1. The example and its explanation stand together in
   `src/CretNet.Platform.Blazor.Ui.Sample/Examples/<Name>Example.razor` and its
   code-behind file. A new entry is listed in its group under `Gallery/Groups`.
2. A feature that shows after an action has `Steps`. Both galleries follow them, so
   try the line in the running one. `ForMocks` puts an open menu, dialog or panel in
   the static catalogue too.
3. Every option has a documentation comment.
4. A change to the clock goes into `wwwroot/static-clock.js` of the sample as well,
   the copy in script for both pages. `tests/ui/static-clock.test.mjs` compares it
   with the real clock on the page.
5. Renew both pages, look at them in a browser and commit them:

```sh
CN_UPDATE_GALLERY=1 dotnet test src/CretNet.Tests.Component --filter GalleryTests
```

In PowerShell, set `$env:CN_UPDATE_GALLERY = "1"` first and remove it afterwards.
The component tests fail when a public control has no entry, when an option has no
explanation, and when a page no longer matches the controls, their examples or
their styles. Use invented names and data, such as Microsoft's fictional
companies.

## When something goes wrong

An error that nobody expected stops a Blazor application, unless something keeps it to its own place.

- `CnErrorBoundary` goes around a page (`Page`), a panel or a small part of a bar (`Compact`). What was in it makes room
  for what went wrong and a button that opens it again. Going to another page does that too.
- `CnDialogHost` does this for every window by itself. The others stay as they are, and the cross still closes it.
- `CnDataGrid` and `CnPicker` say so when their `Provider` throws. So let it throw: an empty page would say that there is
  nothing. A slow answer to an earlier search never takes the place of a newer one.

The words are general, in English and Dutch. A host that knows more registers an `ICnErrorHandler`. It hears of every
error once, so it can log it too, and it can offer something better than trying again:

```csharp
public sealed class ShopErrors(ILogger<ShopErrors> logger) : ICnErrorHandler
{
    public CnErrorWords Handle(Exception exception, string? part)
    {
        logger.LogError(exception, "{Part} went wrong", part ?? "A page");
        return exception is SignedOutException
            ? new("You are signed out", "Sign in to go on.") { Action = new("Sign in", SignInAsync) }
            : new("Something went wrong", "The rest of the shop keeps working.");
    }
}
```

```csharp
builder.Services.AddScoped<ICnErrorHandler, ShopErrors>();
```

## On a phone

Up to 760 pixels wide, the layout is for one thumb. A host that uses `cn-shell.css` gets most of it by itself.

| What | How |
|---|---|
| The places one goes to most | `CnBottomBar` with at most five `CnBottomBarItem`s, at the end of `.cn-shell`. The menu beside the page becomes a drawer, or the host opens it as a window from an item of the bar. |
| What a page is for | `CnButton.Thumb`: `Corner` for adding something to a list, `Wide` for the next step of one thing. A wide one takes the place of the bar. |
| A window | Comes from below, stays above the keyboard and closes when it is pulled down by its title. |
| A shortcut with a finger | `CnSwipe`, around a row or a page. The same must be possible in another way. |
| Short messages | Stand above the bar and the buttons. |
| Fields | Have letters of 16 pixels, because an iPhone enlarges the page for smaller ones. |

Two values say what lies at the bottom, for a host that places something there itself: `--cn-below` is how much the bar
covers, and a host sets `--cn-over-bar` on `:root` when it puts a strip above that bar. For the safe areas of a phone the
page needs `viewport-fit=cover` in its viewport.

`AddCretNetBlazorUi` registers `CnTouch`, which loads `cn-touch.js` for the first control that needs it. One script listens
for the whole page, so a list with a thousand rows costs no more than one with three.

## Feature validation

Temporarily, automatic CI/release runs on main pushes only. Feature commits do
not consume Actions minutes or publish prereleases. Use workflow_dispatch on the
feature ref for build/test validation; it never invokes semantic-release or
publishes packages. The previous develop/*, feature/*, bugfix/* and hotfix/* push
filters can be restored when the owner ends this temporary period. Local builds
and tests remain required. Push filters take effect on the pushed branch. GitHub
requires the workflow_dispatch declaration on the default branch before offering
manual runs; until then run the same build/test commands locally.
