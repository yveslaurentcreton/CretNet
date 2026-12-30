using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class StatusPickerExample
{
    private const string Trigger = ".example-status .cn-status-picker__trigger";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnstatuspicker",
        Controls = [typeof(CnStatusPicker<>)],
        Example = typeof(StatusPickerExample),
        Title = new("Status wijzigen", "Changing a status"),
        Purpose = new(
            "Toont hoe het met iets staat en laat je dat op dezelfde plaats wijzigen, zonder apart venster.",
            "Shows how something stands and lets you change that in the same place, without a separate dialog."),
        Features =
        [
            new("open", new("Openen", "Opening"), new(
                "Klik op de status en je ziet welke statussen er zijn. Klik ernaast of druk op Escape om te sluiten zonder iets te wijzigen.",
                "Click the status and you see which statuses there are. Click beside it or press Escape to close without changing anything."))
            { Steps = [GalleryStep.Click(Trigger)], PointsAt = ".cn-status-picker__menu", Height = 290, ForMocks = true },
            new("choose", new("Een status kiezen", "Picking a status"), new(
                "Klik op een andere status. Het menu sluit en de nieuwe status verschijnt zodra de app hem overneemt.",
                "Click another status. The menu closes and the new status appears as soon as the application takes it over."))
            { Steps = [GalleryStep.Click(Trigger), GalleryStep.Click(".cn-status-picker__menu button:nth-of-type(3)")], PointsAt = ".example-status" },
            new("current", new("Huidige status", "Current status"), new(
                "De huidige status heeft een vinkje. Erop klikken doet niets.",
                "The current status has a check mark. Clicking it does nothing."))
            { Steps = [GalleryStep.Click(Trigger)], PointsAt = ".cn-status-picker__option.is-current", Height = 290 },
            new("forbidden", new("Nu niet mogelijk", "Not possible now"), new(
                "Een status die nu niet mag, blijft zichtbaar maar grijs. Zo weet je dat hij bestaat.",
                "A status that is not allowed now stays visible but grey. That way you know it exists."))
            { Steps = [GalleryStep.Click(Trigger)], PointsAt = ".cn-status-picker__option[disabled]", Height = 290 },
            new("description", new("Uitleg", "Explanation"), new(
                "Onder een status kan een korte uitleg staan, zoals wat hij betekent of waarom hij niet mag.",
                "Below a status there can be a short explanation, such as what it means or why it is not allowed."))
            { Steps = [GalleryStep.Click(Trigger)], PointsAt = ".cn-status-picker__option:has(small)", Height = 290 },
            new("keyboard", new("Met het toetsenbord", "With the keyboard"), new(
                "Het menu begint op de huidige status. De pijltjes slaan over wat niet mag, Home en End gaan naar het begin en het einde, en Enter kiest.",
                "The menu starts on the current status. The arrows skip what is not allowed, Home and End go to the start and the end, and Enter picks."))
            { Steps = [GalleryStep.Click(Trigger)], PointsAt = ".cn-status-picker__option.is-current", Height = 290 },
            new("tones", new("Vier kleuren", "Four colours"), new(
                "De app geeft elke status een kleur: grijs, de accentkleur, oker of rood. Het bolletje, de rand, de achtergrond en de tekst kleuren samen.",
                "The application gives every status a colour: grey, the accent colour, ochre or red. The dot, the border, the background and the text take it together."))
            { PointsAt = ".cn-status-picker:has(.cn-status-picker__readonly)" },
            new("marks", new("Hoe ver het is", "How far it is"), new(
                "In plaats van een bolletje kan een status een teken tonen dat zich vult, ook in het menu.",
                "Instead of a dot, a status can show a mark that fills up, in the menu as well."))
            { Variant = "marks", Steps = [GalleryStep.Click(Trigger)], PointsAt = ".cn-mark", Height = 290 },
            new("prefix", new("Woord ervoor", "Word before it"), new(
                "Een woord vóór de status zegt waarover het gaat.",
                "A word before the status says what it is about."))
            { PointsAt = ".cn-status-picker__prefix" },
            new("readonly", new("Alleen lezen", "Read-only"), new(
                "Wie de status niet mag wijzigen, ziet hetzelfde label zonder pijltje. Erop klikken doet niets.",
                "Someone who may not change the status sees the same pill without an arrow. Clicking it does nothing."))
            { PointsAt = ".cn-status-picker:has(.is-neutral)" },
            new("busy", new("Bezig", "Busy"), new(
                "Terwijl de app de wijziging bewaart, is het label bleek en gaat het menu niet open.",
                "While the application saves the change, the pill is pale and the menu does not open."))
            { Variant = "busy", PointsAt = ".example-status" },
        ],
    };

    private static readonly IReadOnlyList<CnStatusOption<SampleStatus>> Overdue = [new(SampleStatus.Sent, "Te laat", CnStatusTone.Warning)];

    // How far an invoice with this status is on its way to paid.
    private static readonly IReadOnlyList<CnStatusOption<SampleStatus>> Marked =
        [.. SampleInvoices.Statuses.Select(status => status with { Done = status.Value switch { SampleStatus.Paid => 1, SampleStatus.Sent => .5, _ => 0 } })];

    private SampleStatus _status = SampleStatus.Sent;

    [Parameter] public string? Variant { get; set; }
}
