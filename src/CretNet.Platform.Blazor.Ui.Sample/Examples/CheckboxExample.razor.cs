using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class CheckboxExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cncheckbox",
        Controls = [typeof(CnCheckbox)],
        Example = typeof(CheckboxExample),
        Title = new("Vinkje", "Checkbox"),
        Purpose = new(
            "Voor een vraag met ja of nee, en om rijen in een lijst te kiezen.",
            "For a yes or no question, and to choose rows in a list."),
        Features =
        [
            new("toggle", new("Aan en uit", "On and off"), new(
                "Klik op het vakje of op de tekst ernaast. De keuze telt meteen en er is geen derde stand.",
                "Click the box or the text beside it. The choice counts at once and there is no third position."))
            { PointsAt = ".example-active" },
            new("keyboard", new("Toetsenbord", "Keyboard"), new(
                "Met Tab kom je op het vakje, dat dan een gekleurde rand krijgt. De spatiebalk zet het aan of uit.",
                "Tab takes you to the box, which then gets a coloured outline. The space bar turns it on or off."))
            { PointsAt = ".example-active .cn-check-box" },
            new("disabled", new("Niet beschikbaar", "Not available"), new(
                "Het vakje is bleker en reageert niet, maar je ziet nog of het aan of uit staat.",
                "The box is paler and does not respond, but you still see whether it is on or off."))
            { PointsAt = ".cn-check-wrap:has([disabled])" },
            new("long", new("Lange tekst", "Long text"), new(
                "Een lange tekst loopt over meer regels. Het vakje blijft ernaast staan en je kan overal op de tekst klikken.",
                "A long text runs over several lines. The box stays beside it and you can click anywhere on the text."))
            { PointsAt = ".example-agreed" },
            new("list", new("Zonder tekst", "Without text"), new(
                "In een lijst staat het vakje alleen, bijvoorbeeld om rijen te kiezen. Een schermlezer kan dan toch zeggen waarvoor het dient.",
                "In a list the box stands alone, for example to choose rows. A screen reader can still say what it is for."))
            { PointsAt = "td .cn-check-box" },
        ],
    };

    private static readonly IReadOnlyList<CnPickerItem> Invoices = [.. SampleInvoices.Find(null).Take(3)];

    private readonly HashSet<Guid> _chosen = [Invoices[1].Id];
    private bool _active = true;
    private bool _newsletter;
    private bool _agreed;

    private void Choose(Guid invoice, bool chosen)
    {
        if (chosen)
        {
            _chosen.Add(invoice);
        }
        else
        {
            _chosen.Remove(invoice);
        }
    }
}
