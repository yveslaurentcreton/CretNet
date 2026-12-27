using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using CretNet.RichText;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class RichTextEditorExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnrichtexteditor",
        Controls = [typeof(CnRichTextEditor)],
        Example = typeof(RichTextEditorExample),
        Title = new("Tekst met opmaak (HTML)", "Formatted text (HTML)"),
        Purpose = new(
            "Hier typ je rechtstreeks in de opgemaakte tekst, zoals in een tekstverwerker. De tekst wordt bewaard als HTML. De editor hierboven bewaart Markdown en is de keuze voor nieuwe velden.",
            "Here you type straight into the formatted text, as in a word processor. The text is stored as HTML. The editor above stores Markdown and is the choice for new fields."),
        Features =
        [
            new("direct", new("Meteen opgemaakt", "Formatted at once"), new(
                "Je ziet geen tekens zoals ** of ##. Wat er staat, ziet er meteen uit zoals het wordt, dus een apart voorbeeld is er niet.",
                "You see no characters such as ** or ##. What is there looks right at once, so there is no separate preview."))
            { PointsAt = ".rte-editor" },
            new("toolbar", new("Werkbalk", "Toolbar"), new(
                "Selecteer tekst en klik op een knop. Staat de cursor in vette tekst, in een kop of in een lijst, dan kleurt de knop daarvan mee.",
                "Select text and click a button. When the cursor is in bold text, a heading or a list, the button for it is coloured."))
            { PointsAt = ".rte-toolbar" },
            new("underline", new("Onderstrepen", "Underline"), new(
                "Dat kan alleen in deze editor. Markdown kent geen onderstreping.",
                "Only this editor can do that. Markdown has no underline."))
            { PointsAt = "[data-cmd='underline'], .rte-editor u" },
            new("heading", new("Kop", "Heading"), new(
                "De knop maakt van de regel een kop. Nog eens klikken maakt er weer gewone tekst van.",
                "The button turns the line into a heading. A second click makes it plain text again."))
            { PointsAt = "[data-cmd='h3'], .rte-editor h3" },
            new("list", new("Lijsten", "Lists"), new(
                "Een opsomming of een genummerde lijst, van de regels die je selecteert.",
                "A bulleted or a numbered list, of the lines you select."))
            { PointsAt = "[data-cmd='insertUnorderedList'], [data-cmd='insertOrderedList'], .rte-editor ul" },
            new("colour", new("Kleuren", "Colours"), new(
                "Dezelfde vier kleuren als in de editor hierboven, en Geen kleur om ze weer weg te halen. Selecteer eerst de tekst.",
                "The same four colours as in the editor above, and No colour to take them away again. Select the text first."))
            { Steps = [GalleryStep.Click(".cn-palette > .rte-btn")], PointsAt = ".cn-palette__list", Height = 260, ForMocks = true },
            new("paste", new("Plakken", "Pasting"), new(
                "Vet, koppen, lijsten, links en kleuren komen mee, lettertypes en afbeeldingen niet. Van een tabel blijft de tekst over, met een regel per rij zoals hier.",
                "Bold, headings, lists, links and colours come along, fonts and images do not. Of a table the text remains, with a line for each row as here."))
            { Variant = "paste", PointsAt = ".rte-editor" },
            new("link", new("Links", "Links"), new(
                "Een link die je plakt, blijft een link. Een knop om er zelf een te maken is er niet.",
                "A link that you paste stays a link. There is no button to make one yourself."))
            { PointsAt = ".rte-editor a" },
            new("clean", new("Vaste opmaak", "Fixed formatting"), new(
                "Alleen de opmaak van de werkbalk en links worden bewaard. Al de rest, zoals eigen stijlen of scripts, wordt meteen verwijderd.",
                "Only the formatting of the toolbar and links are stored. Everything else, such as own styles or scripts, is removed at once.")),
            new("readonly", new("Alleen lezen", "Read only"), new(
                "De werkbalk verdwijnt en de tekst staat op een grijze achtergrond.",
                "The toolbar disappears and the text stands on a grey ground."))
            { Variant = "readonly", PointsAt = ".rte-editor" },
        ],
    };

    /// <summary>What another program puts on the clipboard.</summary>
    private const string Copied = """
        <h2 style="font-family:serif">Prijzen</h2>
        <table><tr><td>Rek</td><td>€ 120,00</td></tr><tr><td>Laadpunt</td><td>€ 480,00</td></tr></table>
        <p>Prijzen zijn <b>exclusief btw</b>. <span style="color:#c00000">Geldig tot eind oktober.</span></p>
        """;

    private const string Terms =
        "<h3>Levering</h3>"
        + "<p>De rekken komen in <strong>week 44</strong>. Het <u>oude materiaal</u> nemen we mee.</p>"
        + "<ul><li>Plaatsing door twee personen</li><li>Duur: <em>één dag</em></li></ul>"
        + "<p><span data-color=\"oranje\">Parkeren voor de deur kan die dag niet.</span> Alle afspraken staan op <a href=\"https://example.com\">example.com</a>.</p>";

    private string? _text = Terms;
    private string? _variant;

    [Parameter] public string? Variant { get; set; }

    protected override void OnParametersSet()
    {
        if (Variant == _variant)
        {
            return;
        }

        _variant = Variant;
        _text = Variant == "paste" ? CnRichTextSanitizer.Sanitize(Copied) : Terms;
    }
}
