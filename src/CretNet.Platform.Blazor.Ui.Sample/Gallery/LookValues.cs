namespace CretNet.Platform.Blazor.Ui.Sample.Gallery;

/// <summary>One value of a look: its name in a style sheet, what it is for, and what it is when a look leaves it out.</summary>
public sealed record LookValue(string Name, GalleryText Use, string Default);

public sealed record LookGroup(string Id, GalleryText Title, LookValue[] Values);

/// <summary>
/// Every value a look can give. The tests compare this list with the style sheets of the library: a value that
/// is used there stands here, and a colour, a letter or a corner of a control always reads one of them.
/// </summary>
public static class LookValues
{
    public static LookGroup[] Groups { get; } =
    [
        new("colours", new("Kleuren", "Colours"),
        [
            new("--cn-accent", new("De volgende stap, en wat klaar is", "The next step, and what is done"), "#17af3d"),
            new("--cn-accent-hover", new("Hetzelfde als je erover beweegt", "The same when you move over it"), "#128a30"),
            new("--cn-accent-text", new("Hetzelfde als tekst, voor een kleur die op wit te licht is om te lezen", "The same as text, for a colour that is too light to read on white"), "--cn-accent"),
            new("--cn-accent-tint", new("Hetzelfde als lichte achtergrond", "The same as a light background"), "rgba(23, 175, 61, .08)"),
            new("--cn-accent-ink", new("Tekst op de accentkleur", "Text on the accent colour"), "#fff"),
            new("--cn-ground", new("Het scherm", "The screen"), "#f5f5f5"),
            new("--cn-card", new("Wat op het scherm ligt", "What lies on the screen"), "#fff"),
            new("--cn-text", new("Gewone tekst", "Ordinary text"), "#1b1b1b"),
            new("--cn-text-2", new("Uitleg en labels", "Explanation and labels"), "#5f6360"),
            new("--cn-text-3", new("Bijzaak", "Side matters"), "#8c918d"),
            new("--cn-stroke", new("De rand van een knop of een veld", "The border of a button or a field"), "#d6d6d6"),
            new("--cn-stroke-soft", new("De lijn tussen rijen", "The line between rows"), "#e6e6e6"),
            new("--cn-row-hover", new("De rij onder de muis", "The row under the mouse"), "#fafcfa"),
            new("--cn-danger", new("Fout, te laat, verwijderen", "An error, late, deleting"), "#d13438"),
            new("--cn-danger-ink", new("Tekst op die kleur", "Text on that colour"), "#fff"),
            new("--cn-danger-tint", new("Die kleur als lichte achtergrond", "That colour as a light background"), "rgba(209, 52, 56, .10)"),
            new("--cn-warn", new("Opgelet", "Attention"), "#b8860b"),
            new("--cn-warn-edge", new("De rand van een waarschuwing", "The border of a warning"), "#b8860b"),
            new("--cn-warn-tint", new("De achtergrond van een waarschuwing", "The background of a warning"), "rgba(184, 134, 11, .08)"),
            new("--cn-chosen", new("Een gekozen knop, zoals een filter of een menupunt: de achtergrond", "A chosen button, such as a filter or a menu entry: its background"), "--cn-accent-tint"),
            new("--cn-chosen-ink", new("De tekst daarop", "The text on it"), "--cn-accent"),
            new("--cn-chosen-edge", new("De rand daarvan", "Its border"), "--cn-accent"),
            new("--cn-tab", new("De open tab: de tekst en de lijn eronder", "The open tab: its text and the line below it"), "--cn-accent"),
            new("--cn-field-ground", new("De achtergrond van een veld", "The background of a field"), "--cn-card"),
            new("--cn-field-locked", new("De achtergrond van een veld dat vast staat", "The background of a field that is locked"), "--cn-ground"),
            new("--cn-float", new("De achtergrond van een menu of een dialoog", "The background of a menu or a dialog"), "--cn-card"),
            new("--cn-veil", new("Wat achter een dialoog ligt", "What lies behind a dialog"), "rgba(0, 0, 0, .4)"),
            new("--cn-day", new("De gekozen dag of het gekozen uur", "The chosen day or hour"), "--cn-accent"),
            new("--cn-day-ink", new("De tekst daarop", "The text on it"), "#fff"),
            new("--cn-wait", new("Wat nog moet gebeuren, in het teken", "What is still to be done, in the mark"), "--cn-stroke"),
        ]),
        new("shape", new("Hoeken en randen", "Corners and edges"),
        [
            new("--cn-corner-xs", new("Een balkje, een kleurstaal", "A bar, a swatch"), "2 - 3px"),
            new("--cn-corner-s", new("Een knop, een veld, een rij in een menu", "A button, a field, a row of a menu"), "4 - 7px"),
            new("--cn-corner", new("Een kaart, een dialoog, een menu", "A card, a dialog, a menu"), "8 - 12px"),
            new("--cn-corner-round", new("Een label, een filter, een aantal", "A badge, a filter, a count"), "helemaal rond · fully round"),
            new("--cn-line", new("De rand of de schaduw van een kaart", "The edge or the shadow of a card"), "--cn-shadow"),
            new("--cn-lift", new("De schaduw van wat boven het scherm zweeft", "The shadow of what floats above the screen"), "per onderdeel · per control"),
            new("--cn-ring", new("Rond het veld waarin je typt", "Around the field you type in"), "0 0 0 1px --cn-accent inset"),
            new("--cn-ring-danger", new("Rond een veld met een fout", "Around a field with an error"), "0 0 0 1px --cn-danger inset"),
        ]),
        new("heights", new("Hoogtes", "Heights"),
        [
            new("--cn-h", new("Een knop, een menupunt", "A button, a menu entry"), "30 - 34px"),
            new("--cn-h-s", new("Een kleine knop, een filter, een compact veld", "A small button, a filter, a compact field"), "24 - 30px"),
            new("--cn-h-field", new("Een veld", "A field"), "32px"),
            new("--cn-h-row", new("Een rij in een menu, een inklapbaar deel", "A row of a menu, a part that folds"), "30 - 40px"),
        ]),
        new("letters", new("Letters", "Letters"),
        [
            new("--cn-font", new("Het lettertype", "The typeface"), "\"Segoe UI\", system-ui"),
            new("--cn-font-title", new("Het lettertype van titels", "The typeface of titles"), "--cn-font"),
            new("--cn-size-xs", new("Een aantal, een hoofdletterkopje", "A count, a small heading"), "9 - 10.5px"),
            new("--cn-size-s", new("Uitleg, een kolomkop, een label", "Explanation, a column heading, a badge"), "11 - 12.5px"),
            new("--cn-size", new("Gewone tekst en knoppen", "Ordinary text and buttons"), "13 - 14px"),
            new("--cn-size-field", new("Wat je in een veld typt", "What you type in a field"), "13 - 14px"),
            new("--cn-size-l", new("De titel van een kaart of een dialoog", "The title of a card or a dialog"), "14.5 - 16px"),
            new("--cn-size-xl", new("De titel van een scherm, een groot cijfer", "The title of a screen, a large figure"), "20 - 26px"),
            new("--cn-weight-head", new("Hoe vet een kop, een tab of een label is", "How bold a heading, a tab or a badge is"), "600 - 700"),
            new("--cn-weight-strong", new("Hoe vet een naam of een totaal is", "How bold a name or a total is"), "600 - 700"),
            new("--cn-weight-title", new("Hoe vet een titel is", "How bold a title is"), "600"),
            new("--cn-caps", new("Koppen in hoofdletters of niet", "Headings in capitals or not"), "uppercase"),
            new("--cn-caps-gap", new("De ruimte tussen die letters", "The space between those letters"), ".3px - .13em"),
        ]),
        new("movement", new("Beweging", "Movement"),
        [
            new("--cn-speed", new("Hoe snel iets van kleur of plaats verandert", "How fast something changes colour or place"), ".12 - .2s"),
            new("--cn-ease", new("Hoe die beweging verloopt", "How that movement runs"), "ease"),
        ]),
        new("mark", new("Het teken dat zegt hoe ver iets is", "The mark that says how far something is"),
        [
            new("--cn-mark", new("De vorm: een afbeelding, waarvan alleen de omtrek telt", "The shape: a picture, of which only the outline counts"), "een bolletje · a dot"),
            new("--cn-mark-w", new("De breedte", "The width"), "10px"),
            new("--cn-mark-h", new("De hoogte", "The height"), "10px"),
        ]),
    ];
}
