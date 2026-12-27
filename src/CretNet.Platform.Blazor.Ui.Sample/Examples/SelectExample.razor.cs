using System.ComponentModel.DataAnnotations;
using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class SelectExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnselect",
        Controls = [typeof(CnSelect<>)],
        Example = typeof(SelectExample),
        Title = new("Keuzelijst", "Dropdown list"),
        Purpose = new(
            "Kiezen uit een korte, vaste lijst. Moet je eerst zoeken, dan is er het zoekveld hieronder.",
            "Choosing from a short, fixed list. When you have to search first, there is the search field below."),
        Features =
        [
            new("choose", new("Kiezen", "Choosing"), new(
                "Open de lijst en kies een regel. Het scherm bepaalt welke tekst er bij een keuze staat, zoals \"30 dagen\".",
                "Open the list and pick a line. The screen decides which text goes with a choice, such as \"30 dagen\"."))
            { Steps = [GalleryStep.Choose(".example-term select", "2")], PointsAt = ".example-term select" },
            new("native", new("Lijst van je toestel", "The list of your device"), new(
                "Het is de keuzelijst van de browser zelf. Een telefoon toont dus zijn eigen lijst, en op een toetsenbord werken de pijltjes en de eerste letter.",
                "It is the browser's own list. A phone therefore shows its own picker, and on a keyboard the arrows and the first letter work."))
            { PointsAt = ".example-term select" },
            new("placeholder", new("Nog niets gekozen", "Nothing chosen yet"), new(
                "Zolang er niets gekozen is, staat er een hint. Kies je die hint later opnieuw, dan is het veld weer leeg.",
                "A hint shows while nothing is chosen. Choosing that hint again later empties the field."))
            { PointsAt = ".example-language select" },
            new("unknown", new("Waarde buiten de lijst", "Value outside the list"), new(
                "Staat de bewaarde waarde niet meer in de lijst, dan toont het veld een lege regel. Die verdwijnt zodra je iets kiest.",
                "When the saved value is no longer in the list, the field shows an empty line. It disappears as soon as you pick something."))
            { Variant = "unknown", PointsAt = ".example-term select" },
            new("error", new("Foutmelding", "Error message"), new(
                "Een verkeerde of vergeten keuze krijgt een rode rand, met de uitleg eronder.",
                "A wrong or forgotten choice gets a red border, with the explanation below it."))
            { Steps = [GalleryStep.Click(".example-check")], PointsAt = ".example-language .cn-field-error" },
            new("locked", new("Niet te wijzigen", "Not to be changed"), new(
                "Alleen lezen en uitgeschakeld zien er hetzelfde uit: een grijs veld dat niet opengaat. De keuze blijft leesbaar.",
                "Read-only and disabled look the same: a grey field that does not open. The choice stays readable."))
            { PointsAt = "select[disabled]" },
            new("subtle", new("Zonder rand", "Without a border"), new(
                "In een tabel kan de rand weg. Hij verschijnt als je er met de muis over gaat of erin klikt.",
                "In a table the border can go. It appears when you move the mouse over it or click in it."))
            { PointsAt = "tbody tr:first-child select" },
        ],
    };

    private static readonly string[] Languages = ["Nederlands", "Frans", "Engels"];
    private static readonly string[] Currencies = ["Euro", "Pond"];
    private static readonly string[] Units = ["stuk", "meter", "uur"];

    private readonly Line[] _lines = [new("Kabel", 30, "meter"), new("Montage", 4, "uur")];
    private readonly Invoice _invoice = new();
    private EditContext _form = default!;
    private int _term = 30;

    [Parameter] public string? Variant { get; set; }

    private int[] Terms => Variant == "unknown" ? [14, 60] : [14, 30, 60];

    protected override void OnInitialized() => _form = new EditContext(_invoice);

    private sealed class Invoice
    {
        [Required(ErrorMessage = "Kies een taal.")]
        public string? Language { get; set; }
    }

    private sealed class Line(string description, int quantity, string unit)
    {
        public string Description { get; } = description;
        public int Quantity { get; } = quantity;
        public string? Unit { get; set; } = unit;
    }
}
