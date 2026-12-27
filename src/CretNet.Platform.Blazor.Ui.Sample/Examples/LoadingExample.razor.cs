using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class LoadingExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnloading",
        Controls = [typeof(CnLoading)],
        Example = typeof(LoadingExample),
        Title = new("Laden", "Loading"),
        Purpose = new(
            "Een dunne balk toont dat een scherm, of een deel ervan, nog onderweg is.",
            "A thin bar shows that a screen, or a part of it, is still on its way."),
        Features =
        [
            new("bar", new("De balk", "The bar"), new(
                "Er schuift een strookje door zolang het duurt. Hoelang dat nog is, zegt de balk niet.",
                "A strip slides through for as long as it takes. The bar does not say how long that will be."))
            { PointsAt = ".cn-loading" },
            new("content", new("De inhoud", "The content"), new(
                "Is alles er, dan maakt de balk plaats voor de inhoud, in één keer.",
                "Once everything is there, the bar makes way for the content, all at once."))
            { PointsAt = ".example-invoices .cn-grid-table" },
            new("reload", new("Opnieuw laden", "Loading again"), new(
                "Laadt een scherm opnieuw, dan komt de balk terug en verdwijnt de inhoud zolang.",
                "When a screen loads again, the bar comes back and the content disappears meanwhile."))
            { Steps = [GalleryStep.Click(".example-invoices .cn-btn")], PointsAt = ".example-invoices .cn-loading" },
            new("motion", new("Minder beweging", "Less motion"), new(
                "Heb je op je toestel gekozen voor minder beweging, dan staat de balk stil.",
                "If you chose less motion on your device, the bar stands still."))
            { PointsAt = ".cn-loading" },
            new("reader", new("Schermlezer", "Screen reader"), new(
                "Een schermlezer noemt de balk Laden, of een eigen tekst van het scherm.",
                "A screen reader calls the bar Loading, or a text of the screen's own."))
            { PointsAt = ".cn-loading" },
        ],
    };

    private static readonly IReadOnlyList<SampleInvoice> Invoices = SampleInvoices.Page(new(null, 1, 3, null, false)).Items;

    private bool _loading;

    private async Task ReloadAsync()
    {
        _loading = true;
        await Task.Delay(1500);
        _loading = false;
    }
}
