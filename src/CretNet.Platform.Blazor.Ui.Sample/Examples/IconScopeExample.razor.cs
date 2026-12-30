using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class IconScopeExample
{
    // The choices of the panel, in the order it shows them; every group has a caption above it.
    private const string Drawing = ".cn-icon-settings > div:nth-of-type(2) > button";
    private const string Colour = ".cn-icon-settings > div:nth-of-type(4) > button";
    private const string Intensity = ".cn-icon-settings > div:nth-of-type(6) > button";
    private const string Size = ".cn-icon-settings > div:nth-of-type(8) > button";
    private const string Action = ".cn-icon-action-choices > button";

    private static readonly (string Name, CnIconKind Icon)[] Menu =
    [
        ("Start", CnIconKind.Home),
        ("Klanten", CnIconKind.People),
        ("Projecten", CnIconKind.FolderPlan),
        ("Verkoopfacturen", CnIconKind.InvoiceArrowRight),
        ("Aankoopfacturen", CnIconKind.InvoiceArrowLeft),
    ];

    private static readonly CnIconKind[] Signs = [CnIconKind.CheckCircle, CnIconKind.InfoCircle, CnIconKind.Warning, CnIconKind.ErrorCircle];

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cniconscope",
        Controls = [typeof(CnIconScope), typeof(CnIconSettings)],
        Example = typeof(IconScopeExample),
        Title = new("Stijl van iconen", "Icon style"),
        Purpose = new(
            "Eén keuze voor alle iconen in de app. Ze werkt meteen, in het menu, op knoppen en in dialogen. De app kan ze per gebruiker bewaren.",
            "One choice for all icons in the application. It works at once, in the menu, on buttons and in dialogs. The application can store it for each user."),
        Features =
        [
            new("natural", new("Natuurlijk", "Natural"), new(
                "Getekende voorwerpen in hun eigen kleuren.",
                "Drawn objects in their own colours."))
            { PointsAt = $"{Drawing}:nth-child(1)" },
            new("porcelain", new("Porselein", "Porcelain"), new(
                "Witte vormen met één gekleurd accent.",
                "White shapes with one coloured accent."))
            { Steps = [GalleryStep.Click($"{Drawing}:nth-child(2)")], PointsAt = $"{Drawing}:nth-child(2), .example-menu" },
            new("line", new("Lijn", "Line"), new(
                "Dunne lijnen in de kleur van de tekst. Het icoon van het gekozen scherm kleurt dus mee.",
                "Thin lines in the colour of the text, so the icon of the chosen screen takes its colour."))
            { Steps = [GalleryStep.Click($"{Drawing}:nth-child(3)")], PointsAt = $"{Drawing}:nth-child(3), .example-menu" },
            new("category", new("Per categorie", "By category"), new(
                "Iconen die bij elkaar horen, krijgen dezelfde kleur. Bij Gewoon houdt elk icoon zijn eigen kleuren.",
                "Icons that belong together get the same colour. With Own colours each icon keeps its own."))
            { Steps = [GalleryStep.Click($"{Colour}:nth-child(2)")], PointsAt = $"{Colour}:nth-child(2), .example-menu" },
            new("quiet", new("Rustig", "Quiet"), new(
                "Dezelfde iconen met minder felle kleuren.",
                "The same icons with less vivid colours."))
            { Steps = [GalleryStep.Click($"{Intensity}:nth-child(2)")], PointsAt = $"{Intensity}:nth-child(2), .example-menu" },
            new("size", new("Grootte in het menu", "Size in the menu"), new(
                "18, 20, 22 of 26 beeldpunten. Dat geldt alleen voor het menu, de rest van het scherm verandert niet.",
                "18, 20, 22 or 26 pixels. That is only for the menu, the rest of the screen does not change."))
            { Steps = [GalleryStep.Click($"{Size}:nth-child(4)")], PointsAt = $"{Size}:nth-child(4), .example-menu" },
            new("depth", new("Diepte", "Depth"), new(
                "Een lichte schaduw en een verloop in de kleur. Zonder zijn de iconen vlak, zoals hier. Bij een dunne lijn of een omlijning kun je ze niet kiezen.",
                "A light shadow and a gradient in the colour. Without it the icons are flat, as here. You cannot choose it for a thin line or an outline."))
            { Variant = "flat", PointsAt = ".cn-icon-settings > div:nth-of-type(8) + label, .example-menu" },
            new("actions", new("Iconen op knoppen", "Icons on buttons"), new(
                "Die hebben hun eigen stijl, los van de iconen in het menu. Monochroom is een omlijning in de kleur van de tekst.",
                "They have their own style, apart from the icons in the menu. Monochrome is an outline in the colour of the text."))
            { PointsAt = $"{Action}:nth-child(1), .example-actions" },
            new("functional", new("Functionele kleuren", "Functional colours"), new(
                "De kleur zegt wat de knop doet: groen voor bewaren en toevoegen, blauw voor bewerken en kopiëren, rood voor verwijderen.",
                "The colour says what the button does: green for save and add, blue for edit and copy, red for delete."))
            { Steps = [GalleryStep.Click($"{Action}:nth-child(2)")], PointsAt = $"{Action}:nth-child(2), .example-actions" },
            new("coloured", new("Kleurvlakken", "Colour surfaces"), new(
                "Getekende voorwerpen op de knoppen, elk in de kleur van zijn soort.",
                "Drawn objects on the buttons, each in the colour of its kind."))
            { Steps = [GalleryStep.Click($"{Action}:nth-child(3)")], PointsAt = $"{Action}:nth-child(3), .example-actions" },
            new("materials", new("Natuurlijke materialen", "Natural materials"), new(
                "Dezelfde voorwerpen in hun eigen kleuren, zoals de natuurlijke iconen in het menu. De diepte gaat dan vanzelf aan.",
                "The same objects in their own colours, like the natural icons in the menu. Depth then goes on by itself."))
            { Steps = [GalleryStep.Click($"{Action}:nth-child(4)")], PointsAt = $"{Action}:nth-child(4), .example-actions" },
            new("delete", new("Verwijderen in rood", "Delete in red"), new(
                "Het vuilnisbakje is rood, welke stijl je ook kiest. Zet je het vinkje uit, dan verdwijnt dat rood, zoals hier.",
                "The bin is red, whichever style you choose. With the check mark off that red disappears, as here."))
            { Variant = "plain", PointsAt = ".cn-icon-settings > label:last-of-type, .example-delete" },
            new("accent", new("Op de hoofdknop", "On the main button"), new(
                "Daar is een icoon altijd een witte omlijning, welke stijl je ook kiest. Zo blijft het leesbaar.",
                "There an icon is always a white outline, whichever style you choose, so it stays legible."))
            { PointsAt = ".example-actions .cn-btn--accent" },
            new("signs", new("Gelukt, uitleg, fout", "Success, information, error"), new(
                "De tekens voor gelukt, uitleg, waarschuwing en fout houden in elke stijl hun kleur.",
                "The signs for success, information, warning and error keep their colour in every style."))
            { PointsAt = ".example-signs" },
        ],
    };

    private CnIconAppearance _things = new(CnIconStyle.Natural);
    private CnActionIconAppearance _actions = new();
    private string? _variant;

    [Parameter] public string? Variant { get; set; }

    protected override void OnParametersSet()
    {
        if (Variant == _variant)
        {
            return;
        }

        _variant = Variant;
        _things = new(CnIconStyle.Natural, Depth: Variant != "flat");
        _actions = new(DestructiveColor: Variant != "plain");
    }
}
