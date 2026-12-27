using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Dialogs;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class PickerGridDialogExample
{
    private const string Magnifier = ".example-search .cn-picker-btn:last-child";
    private const string AmountHeader = ".cn-dialog th:nth-child(5) .cn-grid-sort";
    private const string NextPage = ".cn-dialog .cn-grid-footer .cn-btn:last-child";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnpickergriddialog",
        Controls = [typeof(CnPickerGridDialog<>)],
        Example = typeof(PickerGridDialogExample),
        Title = new("Uitgebreid zoeken", "Advanced search"),
        Purpose = new(
            "Een venster met een volledige lijst, voor als typen in het zoekveld niet volstaat.",
            "A dialog with a full list, for when typing in the search field is not enough."),
        Features =
        [
            new("open", new("Openen", "Opening"), new(
                "Klik op het vergrootglas in het veld. Het venster toont een gewone lijst, hier met dezelfde kolommen als de lijst met facturen.",
                "Click the magnifier in the field. The dialog shows an ordinary list, here with the same columns as the list of invoices."))
            { Steps = [GalleryStep.Click(Magnifier)], PointsAt = ".cn-dialog", Height = 440, ForMocks = true },
            new("choose", new("Een rij kiezen", "Picking a row"), new(
                "Klik op een rij. Het venster sluit en je keuze staat in het veld.",
                "Click a row. The dialog closes and your choice is in the field."))
            { Steps = [GalleryStep.Click(Magnifier), GalleryStep.Click(".cn-dialog tbody tr:nth-child(3)")], PointsAt = ".example-search .cn-picker-inputwrap" },
            new("search", new("Zoeken", "Search"), new(
                "Typ in het zoekveld en de lijst past zich aan zodra je even stopt.",
                "Type in the search field and the list adapts as soon as you pause."))
            { Steps = [GalleryStep.Click(Magnifier), GalleryStep.Type(".cn-dialog .cn-grid-search input", "toys")], PointsAt = ".cn-dialog .cn-grid-search input", Height = 440 },
            new("empty", new("Niets gevonden", "Nothing found"), new(
                "Past er geen enkele rij, dan zegt de lijst dat in een paar woorden.",
                "When not a single row matches, the list says so in a few words."))
            { Steps = [GalleryStep.Click(Magnifier), GalleryStep.Type(".cn-dialog .cn-grid-search input", "zzz")], PointsAt = ".cn-dialog .cn-grid-empty", Height = 440 },
            new("sort", new("Sorteren", "Sort"), new(
                "Een klik op een kolomkop sorteert, een tweede klik keert de volgorde om. Zo vind je ook iets waarvan je de naam niet weet.",
                "A click on a column header sorts, a second click turns the order around. So you also find something without knowing its name."))
            { Steps = [GalleryStep.Click(Magnifier), GalleryStep.Click(AmountHeader), GalleryStep.Click(AmountHeader)], PointsAt = AmountHeader, Height = 440 },
            new("paging", new("Bladeren", "Paging"), new(
                "Met de pijlen onderaan ga je naar de volgende of de vorige pagina. Een pagina telt standaard tien rijen.",
                "The arrows at the bottom take you to the next or the previous page. A page holds ten rows by default."))
            { Steps = [GalleryStep.Click(Magnifier), GalleryStep.Click(NextPage)], PointsAt = ".cn-dialog .cn-grid-footer .cn-card-hint", Height = 440 },
            new("close", new("Sluiten zonder keuze", "Closing without a choice"), new(
                "Het kruisje of een klik naast het venster sluit het. Wat er in het veld stond, blijft staan.",
                "The cross, or a click beside the dialog, closes it. What was in the field stays there."))
            { Steps = [GalleryStep.Click(Magnifier)], PointsAt = ".cn-dialog-header .cn-btn", Height = 440 },
        ],
    };

    private Guid? _invoice;

    /// <summary>Opens the search dialog, as an application does for the magnifier of a picker.</summary>
    internal static async Task<CnPickerItem?> SearchAsync(CnDialogService dialogs)
    {
        var parameters = new Dictionary<string, object>
        {
            [nameof(CnPickerGridDialog<SampleInvoice>.Provider)] = (Func<CnGridRequest, Task<CnGridPage<SampleInvoice>>>)PageAsync,
            [nameof(CnPickerGridDialog<SampleInvoice>.Columns)] = Columns,
            [nameof(CnPickerGridDialog<SampleInvoice>.PageSize)] = 5,
        };
        var invoice = await dialogs.ShowAsync<CnPickerGridDialog<SampleInvoice>, SampleInvoice>("Factuur zoeken", parameters, width: "760px");
        return invoice is null ? null : SampleInvoices.PickerItem(invoice);
    }

    private static Task<CnGridPage<SampleInvoice>> PageAsync(CnGridRequest request) => Task.FromResult(SampleInvoices.Page(request));

    private static Task<IReadOnlyList<CnPickerItem>> FindAsync(string? search) => Task.FromResult(SampleInvoices.Find(search));
}
