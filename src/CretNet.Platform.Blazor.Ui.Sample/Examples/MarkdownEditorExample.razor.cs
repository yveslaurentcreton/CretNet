using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class MarkdownEditorExample
{
    private const string Editor = ".example-introduction";
    private const string Result = $"{Editor} .cn-md-doc";
    private const string BoldButton = $"{Editor} [title*='Ctrl+B']";
    private const string HeadingButton = $"{Editor} .cn-md-btn:nth-child(3)";
    private const string NumberedListButton = $"{Editor} .cn-md-btn:nth-child(7)";
    private const string LinkButton = $"{Editor} [title*='Ctrl+K']";
    private const string ColourButton = $"{Editor} .cn-palette > .cn-md-btn";
    private const string ClearButton = $"{Editor} .cn-md-btn:nth-child(10)";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnmarkdowneditor",
        Controls = [typeof(CnMarkdownEditor), typeof(CnMarkdownView), typeof(CnPaletteButton)],
        Example = typeof(MarkdownEditorExample),
        Title = new("Tekst met opmaak", "Formatted text"),
        Purpose = new(
            "Voor langere tekst die ook op papier komt, zoals de inleiding van een offerte. Je typt gewone tekst met enkele tekens voor de opmaak en ziet ernaast het resultaat.",
            "For longer text that also ends up on paper, such as the introduction of a quote. You type plain text with a few characters for the formatting and see the result beside it."),
        Features =
        [
            new("bold", new("Vet en cursief", "Bold and italic"), new(
                "Selecteer tekst en klik op de knop. Zonder selectie komt er een voorbeeldwoord in de tekst, dat je meteen kunt overtypen.",
                "Select text and click the button. Without a selection a sample word appears in the text, ready to be typed over."))
            { Steps = [GalleryStep.Click(BoldButton)], PointsAt = $"{BoldButton}, {Result} > p:last-child strong" },
            new("shortcuts", new("Sneltoetsen", "Keyboard shortcuts"), new(
                "Ctrl+B maakt vet, Ctrl+I cursief en Ctrl+K een link. Nog eens drukken haalt vet of cursief weer weg. Ctrl+Z draait ook een klik op een knop terug.",
                "Ctrl+B makes bold, Ctrl+I italic and Ctrl+K a link. Pressing again removes bold or italic. Ctrl+Z also undoes a click on a button."))
            { PointsAt = $"{Editor} [title*='Ctrl']" },
            new("heading", new("Koppen", "Headings"), new(
                "H2 maakt van de regel een kop, H3 een tussentitel. Meer niveaus zijn er niet. Nog eens klikken maakt er weer gewone tekst van.",
                "H2 turns the line into a heading, H3 into a subheading. There are no other levels. A second click makes it plain text again."))
            { Steps = [GalleryStep.Click(HeadingButton)], PointsAt = $"{HeadingButton}, {Result} > h2:last-child" },
            new("list", new("Lijsten", "Lists"), new(
                "Een opsomming of een genummerde lijst, voor elke regel die je selecteert. Met spaties vooraan maak je een lijst in een lijst.",
                "A bulleted or a numbered list, for every line you select. Spaces at the start make a list within a list."))
            { Steps = [GalleryStep.Click(NumberedListButton)], PointsAt = $"{NumberedListButton}, {Result} > ol, {Result} > ul" },
            new("link", new("Links", "Links"), new(
                "Selecteer een woord, klik op de knop en vul het adres in. Selecteer je een webadres, dan is het meteen een link. Links openen in een nieuw tabblad.",
                "Select a word, click the button and fill in the address. A web address that you select becomes a link at once. Links open in a new tab."))
            { Steps = [GalleryStep.Click(LinkButton)], PointsAt = $"{LinkButton}, {Result} > p:last-child a:last-child" },
            new("colour", new("Vier kleuren", "Four colours"), new(
                "Tekst kan groen, blauw, oranje of rood zijn, en niets anders. Een klik naast het menu of Escape sluit het.",
                "Text can be green, blue, orange or red, and nothing else. A click beside the menu or Escape closes it."))
            { Steps = [GalleryStep.Click(ColourButton)], PointsAt = ".cn-palette__list", ForMocks = true },
            new("clear", new("Opmaak wissen", "Clear formatting"), new(
                "Haalt vet, cursief, kleuren, links en koppen uit de tekst die je selecteert. Zonder selectie zegt een melding wat je eerst moet doen.",
                "Takes bold, italic, colours, links and headings out of the text you select. Without a selection a message says what to do first."))
            { Steps = [GalleryStep.Click(ClearButton)], PointsAt = $"{ClearButton}, .cn-toast" },
            new("table", new("Tabellen", "Tables"), new(
                "Een tabel typ je met rechte streepjes tussen de kolommen, of je plakt ze uit een ander programma. Een knop is er niet voor.",
                "You type a table with vertical bars between the columns, or paste it from another program. There is no button for it."))
            { PointsAt = $"{Result} table" },
            new("preview", new("Voorbeeld", "Preview"), new(
                "Alleen het resultaat, zoals het op papier komt. De knoppen voor de opmaak staan dan uit.",
                "Only the result, as it will be on paper. The formatting buttons are off in this view."))
            { Steps = [GalleryStep.Click($"{Editor} .cn-md-mode[data-mode='preview']")], PointsAt = $"{Editor} .cn-md-modes" },
            new("write", new("Alleen schrijven", "Writing only"), new(
                "De tekst krijgt de volle breedte. Naast elkaar toont tekst en voorbeeld samen, en op een smal scherm staan ze onder elkaar.",
                "The text gets the full width. Side by side shows text and preview together, and on a narrow screen they stand below each other."))
            { Steps = [GalleryStep.Click($"{Editor} .cn-md-mode[data-mode='write']")], PointsAt = $"{Editor} .cn-md-modes" },
            new("html", new("HTML blijft tekst", "HTML stays text"), new(
                "Het voorbeeld volgt wat je typt. HTML wordt niet uitgevoerd: ze staat er letterlijk, zoals hier.",
                "The preview follows what you type. HTML is not carried out: it is shown literally, as here."))
            { Steps = [GalleryStep.Type($"{Editor} textarea", "De levering is in <b>week 44</b>.")], PointsAt = Result },
            new("paste", new("Plakken", "Pasting"), new(
                "Tekst uit een tekstverwerker of van een webpagina houdt haar koppen, lijsten, tabellen en links. Een melding noemt wat niet meekomt, zoals onderstreping.",
                "Text from a word processor or a web page keeps its headings, lists, tables and links. A message names what was left out, such as underline."))
            { Variant = "paste", PointsAt = ".cn-toast" },
            new("limit", new("Maximumlengte", "Maximum length"), new(
                "De teller wordt rood als je over de grens gaat. Je tekst blijft staan, er wordt niets afgekapt.",
                "The counter turns red when you pass the limit. Your text stays, nothing is cut off."))
            { Steps = [GalleryStep.Type(".example-comment textarea", LongComment)], PointsAt = ".cn-md-count--over" },
            new("compact", new("Klein formaat", "Small size"), new(
                "Voor een opmerking of een korte notitie: vier knoppen, en alleen schrijven of voorbeeld. Zolang er niets staat, zegt een lichte tekst wat er hoort.",
                "For a comment or a short note: four buttons, and only writing or preview. While it is empty, a light text says what belongs there."))
            { PointsAt = ".example-comment .cn-md" },
            new("readonly", new("Alleen lezen", "Read only"), new(
                "Typen en opmaken kan niet, wisselen tussen tekst en voorbeeld wel. Staat het veld helemaal uit, dan kan ook dat niet.",
                "You cannot type or format, but you can switch between text and preview. When the field is off altogether, that is not possible either."))
            { Variant = "readonly", PointsAt = $"{Editor} .cn-md-modes" },
            new("required", new("Fout", "Error"), new(
                "Klopt er iets niet, dan krijgt het hele veld een rode rand en staat de reden eronder.",
                "When something is wrong, the whole field gets a red border, with the reason below it."))
            { Variant = "required", PointsAt = ".cn-field-error" },
            new("view", new("Alleen tonen", "Display only"), new(
                "Dezelfde tekst elders in de app, zonder editor. Dat kan gewoon tussen de rest, zoals hier, of op een wit blad zoals in het voorbeeld hierboven.",
                "The same text elsewhere in the application, without an editor. It can sit among the rest, as here, or on a white sheet as in the preview above."))
            { PointsAt = ".demo-card-item .cn-md-doc" },
        ],
    };

    private const string LongComment =
        "De rekken staan er. De vloer moet nog gemarkeerd worden en de sleutelkast hangt nog op de oude plaats, naast de deur van het magazijn.";

    private const string Comment = """
        Rekken besteld, levering *vrijdag*. Nog te doen:
        - vloer markeren
        - [sleutelkast verplaatsen]{.oranje}
        """;

    /// <summary>What a word processor puts on the clipboard.</summary>
    private const string Copied = """
        <h2>Gebruik</h2>
        <p>De stalling is <b>dag en nacht</b> open met een <u>badge</u>.</p>
        <ul><li>Personeel</li><li>Bezoekers, met een <span style="color:#c00000">tijdelijke badge</span></li></ul>
        """;

    private const string Introduction = """
        **Situatie**
        De fietsenstalling is vol en bezoekers vinden geen plaats.
        ## Voorstel
        - Nieuwe rekken in twee zones:
          - personeel
          - bezoekers
        - Twee laadpunten
        ### Planning
        | Fase | Wanneer |
        |---|---|
        | Rekken | week 44 |
        ### Goed om te weten
        [Onderhoud inbegrepen]{.accent}, prijzen *exclusief btw*.
        Meer uitleg op [example.com](https://example.com).
        Contact tijdens de werken
        """;

    private readonly EditContext _form;
    private readonly ValidationMessageStore _errors;

    private CnMarkdownEditor _empty = default!;

    // Without a selection the toolbar works at the end of the text, hence the space.
    private string? _introduction = Introduction + " ";

    private string? _comment;
    private string? _text;

    public MarkdownEditorExample()
    {
        _form = new EditContext(this);
        _errors = new ValidationMessageStore(_form);
    }

    [Parameter] public string? Variant { get; set; }

    protected override void OnParametersSet()
    {
        _errors.Clear();
        if (Variant == "required")
        {
            _errors.Add(() => _text!, "Een inleiding is verplicht.");
        }

        if (Variant != "paste")
        {
            _text = null;
        }
    }

    /// <summary>Hands over the copied text the way the browser does when a person pastes.</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (Variant == "paste" && _text is null)
        {
            await _empty.OnPasteHtmlAsync(Copied, null, 0, 0);
        }
    }
}
