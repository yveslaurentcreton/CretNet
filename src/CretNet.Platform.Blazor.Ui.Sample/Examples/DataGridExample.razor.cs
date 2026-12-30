using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class DataGridExample
{
    private const string AmountHeader = "th:nth-child(5) .cn-grid-sort";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cndatagrid",
        Controls = [typeof(CnDataGrid<>), typeof(CnGridColumn<>)],
        Example = typeof(DataGridExample),
        Title = new("Lijst", "List"),
        Purpose = new(
            "Elke lijst in de app. Zoeken, filteren, sorteren en bladeren zitten overal op dezelfde plaats en werken overal hetzelfde.",
            "Every list in the application. Search, filters, sorting and paging sit in the same place and work the same everywhere."),
        Features =
        [
            new("search", new("Zoeken", "Search"), new(
                "Typ in het zoekveld. De lijst zoekt vanzelf zodra je even stopt en begint weer op de eerste pagina.",
                "Type in the search field. The list searches by itself when you pause and starts again on the first page."))
            { Steps = [GalleryStep.Type(".cn-grid-search input", "fabrikam")], PointsAt = ".cn-grid-search input" },
            new("sort", new("Sorteren", "Sort"), new(
                "Klik op een kolomkop. Nog eens klikken keert de volgorde om. Een kolom zonder sorteerveld heeft geen klikbare kop.",
                "Click a column header. A second click turns the order around. A column without a sort field has no clickable header."))
            { Steps = [GalleryStep.Click(AmountHeader), GalleryStep.Click(AmountHeader)], PointsAt = AmountHeader },
            new("filter", new("Filteren", "Filter"), new(
                "Knoppen naast het zoekveld, die het scherm zelf bepaalt. Een filter brengt je terug naar de eerste pagina.",
                "Buttons beside the search field, which the screen itself decides. A filter takes you back to the first page."))
            { Steps = [GalleryStep.Click(".cn-chip:nth-child(3)")], PointsAt = ".cn-chip--on" },
            new("paging", new("Bladeren", "Paging"), new(
                "Onderaan staan de pagina, het aantal pagina's en het totale aantal rijen. Een pagina telt standaard twintig rijen.",
                "The footer shows the page, the number of pages and the total number of rows. A page holds twenty rows by default."))
            { Steps = [GalleryStep.Click(".cn-grid-footer .cn-btn:last-child")], PointsAt = ".cn-grid-footer .cn-card-hint" },
            new("row", new("Klikken op een rij", "Clicking a row"), new(
                "Een klik op een rij opent iets: meestal de detailpagina, of zoals hier extra uitleg onder de rij.",
                "A click on a row opens something: usually the detail page, or, as here, more detail below the row."))
            { Steps = [GalleryStep.Click("tbody tr:nth-child(3)")], PointsAt = ".cn-grid-row-detail" },
            new("toolbar", new("Acties", "Actions"), new(
                "Toevoegen en Meer staan rechts en blijven bij elkaar, ook als de werkbalk op een smal scherm over twee regels loopt.",
                "Add and More sit on the right and stay together, also when the toolbar wraps on a narrow screen."))
            { PointsAt = ".cn-grid-actions" },
            new("cell", new("Knop in een rij", "Button in a row"), new(
                "Een cel kan alles bevatten, zoals een label of een knop. Klikken op de knop opent de rij niet.",
                "A cell can hold anything, such as a badge or a button. Clicking the button does not open the row."))
            { PointsAt = "tbody tr:first-child .cn-btn" },
            new("columns", new("Kolommen", "Columns"), new(
                "Per kolom stel je breedte en uitlijning in. Bedragen staan rechts, zodat de cijfers onder elkaar vallen.",
                "Each column has its own width and alignment. Amounts sit on the right, so the figures line up."))
            { PointsAt = "tbody td:nth-child(5)" },
            new("dim", new("Gedimde rij", "Dimmed row"), new(
                "Wat afgehandeld is, kan grijs worden in plaats van te verdwijnen.",
                "What is done can turn grey instead of disappearing."))
            { PointsAt = ".cn-grid-row--done" },
            new("summary", new("Totaal onderaan", "Total in the footer"), new(
                "Links onderaan is plaats voor een samenvatting, zoals het openstaande bedrag.",
                "The left of the footer has room for a summary, such as the amount outstanding."))
            { PointsAt = ".cn-grid-summary" },
            new("cards", new("Kaarten in plaats van rijen", "Cards instead of rows"), new(
                "Dezelfde lijst, met dezelfde zoekbalk en hetzelfde bladeren, maar met een eigen weergave per item.",
                "The same list, with the same search and paging, but with a presentation of its own for each item."))
            { Variant = "cards" },
            new("empty", new("Niets gevonden", "Nothing found"), new(
                "Een lege lijst zegt dat in een paar woorden. Het scherm kan een eigen tekst meegeven.",
                "An empty list says so in a few words. The screen can supply its own text."))
            { Steps = [GalleryStep.Type(".cn-grid-search input", "zzz")], PointsAt = ".cn-grid-empty" },
            new("failed", new("Geen antwoord", "No answer"), new(
                "Kwamen de rijen niet, dan zegt de lijst dat, met een knop om het opnieuw te proberen. Wat er al stond, blijft staan. De lijst zegt nooit dat er niets is.",
                "When the rows did not come, the list says so, with a button to try again. What was there already stays. The list never says that there is nothing."))
            { Variant = "failed", PointsAt = ".cn-grid-failed" },
        ],
    };

    [Parameter] public string? Variant { get; set; }

    private CnDataGrid<SampleInvoice> _grid = default!;
    private SampleStatus? _status;
    private string? _open;

    private Task<CnGridPage<SampleInvoice>> PageAsync(CnGridRequest request) => Task.FromResult(SampleInvoices.Page(request, _status));

    private int _asked;

    private Task<CnGridPage<SampleInvoice>> PageLaterAsync(CnGridRequest request) =>
        _asked++ == 0 ? throw new HttpRequestException("Failed to fetch") : PageAsync(request);

    private string Pressed(SampleStatus? status) => _status == status ? "true" : "false";

    private bool IsOpen(SampleInvoice invoice) => invoice.Number == _open;

    private void Toggle(SampleInvoice invoice) => _open = IsOpen(invoice) ? null : invoice.Number;

    private string? ClassOf(SampleInvoice invoice)
    {
        if (IsOpen(invoice))
        {
            return "cn-grid-row--open";
        }

        return invoice.Status == SampleStatus.Cancelled ? "cn-grid-row--done" : null;
    }

    private Task FilterAsync(SampleStatus? status)
    {
        _status = status;
        return _grid.ResetAsync();
    }
}
