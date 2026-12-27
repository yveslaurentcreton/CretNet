using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using CretNet.Platform.Blazor.Ui.Theme;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ColoursExample
{
    private static readonly (string Name, string Theme)[] Themes = [("Licht", "light"), ("Donker", "dark"), ("Systeem", "system")];

    private static readonly (string Name, string Colour)[] Accents =
    [
        ("Groen", CnThemeService.DefaultAccent),
        ("Blauw", "#2b6cb0"),
        ("Paars", "#7b4fb5"),
    ];

    private static readonly string[] CalendarColours = ["blue", "purple", "teal", "pink", "orange", "sky", "yellow", "slate"];

    private static readonly (string Id, string Title, Swatch[] Swatches)[] Groups =
    [
        ("accent", "Accent",
        [
            Fill("--cn-accent", "Hoofdactie, gekozen"),
            Fill("--cn-accent-hover", "Als je erover beweegt"),
            Fill("--cn-accent-tint", "Achtergrond"),
        ]),
        ("ground", "Achtergrond",
        [
            Fill("--cn-ground", "Scherm"),
            Fill("--cn-card", "Kaart, dialoog, veld"),
            Fill("--cn-row-hover", "Rij onder de muis"),
        ]),
        ("text", "Tekst",
        [
            Fill("--cn-text", "Gewone tekst"),
            Fill("--cn-text-2", "Uitleg, label"),
            Fill("--cn-text-3", "Bijzaak"),
        ]),
        ("stroke", "Rand",
        [
            Fill("--cn-stroke", "Veld, knop"),
            Fill("--cn-stroke-soft", "Lijn tussen rijen"),
        ]),
        ("signal", "Signaal",
        [
            Fill("--cn-danger", "Fout, verwijderen"),
            Fill("--cn-warn", "Opgelet"),
            Fill("--cn-lane-phys", "Gelukt"),
            Fill("--cn-lane-fin", "Uitleg"),
        ]),
        ("shape", "Vorm",
        [
            new("--cn-radius", "Kaart, dialoog", "border:1px solid var(--cn-text-3);border-radius:var(--cn-radius)"),
            new("--cn-radius-s", "Veld, knop", "border:1px solid var(--cn-text-3);border-radius:var(--cn-radius-s)"),
            new("--cn-shadow", "Kaart, menu", "border-radius:var(--cn-radius-s);background:var(--cn-card);box-shadow:var(--cn-shadow)"),
        ]),
    ];

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "colours",
        Example = typeof(ColoursExample),
        Title = new("Kleuren en thema", "Colours and theme"),
        Purpose = new(
            "Elke kleur heeft een naam en staat op één plaats. Alle schermen gebruiken die namen, dus licht, donker en een andere accentkleur werken overal vanzelf.",
            "Every colour has a name and is kept in one place. All screens use those names, so light, dark and another accent colour work everywhere by themselves."),
        Features =
        [
            new("theme", new("Licht en donker", "Light and dark"), new(
                "Licht, donker, of Systeem om je toestel te volgen. Klik op een knop en de hele pagina verandert mee. Een app onthoudt je keuze in de browser.",
                "Light, dark, or System to follow your device. Click a button and the whole page changes. An application remembers your choice in the browser."))
            { PointsAt = ".example-theme" },
            new("accent", new("Accentkleur", "Accent colour"), new(
                "Voor de hoofdactie en voor wat gekozen is. Er hoort een donkere tint bij voor als je erover beweegt, en een heel lichte als achtergrond.",
                "For the main action and for what is chosen. It comes with a darker shade for when you move over it, and a very light one as a background."))
            { PointsAt = ".example-accent" },
            new("other", new("Andere accentkleur", "Another accent colour"), new(
                "Elke app heeft haar eigen accentkleur en kan de gebruiker een andere laten kiezen. De twee andere tinten volgen vanzelf.",
                "Every application has its own accent colour and can let the user choose another. The two other shades follow by themselves."))
            { Steps = [GalleryStep.Click(".cn-company-accent:nth-child(2)")], PointsAt = ".example-preview, .example-accent" },
            new("ground", new("Achtergronden", "Backgrounds"), new(
                "Het scherm zelf, wat erop ligt zoals een kaart of een veld, en de rij waar je met de muis over gaat.",
                "The screen itself, what lies on it such as a card or a field, and the row under the mouse."))
            { PointsAt = ".example-ground" },
            new("text", new("Drie tinten tekst", "Three shades of text"), new(
                "Van gewone tekst over uitleg en labels tot bijzaken. Hoe zachter, hoe minder belangrijk.",
                "From normal text through explanation and labels to side matters. The softer, the less important."))
            { PointsAt = ".example-text" },
            new("stroke", new("Randen", "Borders"), new(
                "Een duidelijke rand voor velden en knoppen, een zachte voor de lijnen tussen rijen.",
                "A clear border for fields and buttons, a soft one for the lines between rows."))
            { PointsAt = ".example-stroke" },
            new("signal", new("Signalen", "Signals"), new(
                "Rood voor een fout of iets dat verdwijnt, oker om op te letten, groen voor gelukt en blauw voor uitleg.",
                "Red for an error or something that disappears, ochre to pay attention, green for success and blue for information."))
            { PointsAt = ".example-signal" },
            new("shape", new("Hoeken en schaduw", "Corners and shadow"), new(
                "Een kaart en een dialoog hebben rondere hoeken dan een veld of een knop. Een zachte schaduw tilt een kaart of een menu op.",
                "A card and a dialog have rounder corners than a field or a button. A soft shadow lifts a card or a menu."))
            { PointsAt = ".example-shape" },
            new("calendar", new("Agendakleuren", "Calendar colours"), new(
                "Acht kleuren om blokken in een agenda uit elkaar te houden. In het donker zijn ze lichter.",
                "Eight colours to tell blocks in a calendar apart. In dark they are lighter."))
            { PointsAt = ".example-calendar" },
        ],
    };

    private string _accent = CnThemeService.DefaultAccent;

    /// <summary>The accent with the two shades that cn-theme.js derives from it, for this example only.</summary>
    private string? AccentStyle => _accent == CnThemeService.DefaultAccent
        ? null
        : $"--cn-accent:{_accent};--cn-accent-hover:color-mix(in srgb,{_accent} 78%,black);--cn-accent-tint:{_accent}14";

    private static Swatch Fill(string token, string use) =>
        new(token, use, $"border:1px solid var(--cn-stroke);border-radius:var(--cn-radius-s);background:var({token})");

    private sealed record Swatch(string Token, string Use, string Style);
}
