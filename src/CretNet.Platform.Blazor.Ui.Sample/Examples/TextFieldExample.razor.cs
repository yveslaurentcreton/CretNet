using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class TextFieldExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cntextfield",
        Controls = [typeof(CnTextField), typeof(CnTextArea)],
        Example = typeof(TextFieldExample),
        Title = new("Tekstveld", "Text field"),
        Purpose = new(
            "Voor korte tekst op één regel, zoals een naam of een referentie, en voor een notitie van meer regels.",
            "For short text on one line, such as a name or a reference, and for a note of several lines."),
        Features =
        [
            new("typing", new("Typen", "Typing"), new(
                "Het scherm volgt elke letter, je hoeft het veld niet eerst te verlaten. Hier komt de naam meteen in de regel eronder.",
                "The screen follows every letter, you do not have to leave the field first. Here the name shows at once in the line below."))
            { Steps = [GalleryStep.Type(".example-name input", "Contoso")], PointsAt = ".example-echo" },
            new("label", new("Label boven het veld", "Label above the field"), new(
                "Het label zegt wat je invult. Klik je op het label, dan staat de cursor in het veld.",
                "The label says what to fill in. Click the label and the cursor is in the field."))
            { PointsAt = ".example-name .cn-label" },
            new("placeholder", new("Voorbeeld in het veld", "Hint in the field"), new(
                "Een leeg veld kan in het grijs tonen wat er moet komen. Die tekst verdwijnt zodra je typt en telt niet als waarde.",
                "An empty field can show in grey what belongs there. That text goes away as soon as you type and does not count as a value."))
            { PointsAt = ".example-name input" },
            new("readonly", new("Alleen lezen", "Read-only"), new(
                "Je kan de tekst selecteren en kopiëren, maar niet veranderen. Het veld heeft dan een grijze achtergrond.",
                "You can select and copy the text, but not change it. The field then has a grey background."))
            { PointsAt = ".cn-input[readonly]" },
            new("disabled", new("Niet beschikbaar", "Not available"), new(
                "Het veld ziet er hetzelfde uit als bij alleen lezen, maar je kan er niet in klikken en Tab slaat het over.",
                "The field looks the same as a read-only one, but you cannot click into it and Tab skips it."))
            { PointsAt = ".cn-input[disabled]" },
            new("lines", new("Meer regels", "Several lines"), new(
                "Enter begint een nieuwe regel. Met het hoekje rechtsonder maak je het veld hoger. Hoeveel regels je ziet, kiest het scherm; standaard zijn het er vier.",
                "Enter starts a new line. The corner at the bottom right makes the field taller. The screen chooses how many lines you see; the default is four."))
            { PointsAt = "textarea" },
            new("compact", new("Compact", "Compact"), new(
                "Een lager veld met een rustiger label, voor de kopregel van een venster of een lijn van een document.",
                "A lower field with a quieter label, for the header row of a dialog or a line of a document."))
            { PointsAt = ".cn-field--compact" },
            new("subtle", new("Zonder rand", "Without a border"), new(
                "In een lijst oogt een veld als gewone tekst. De rand verschijnt als je erover gaat of erin typt.",
                "In a list a field looks like plain text. The border appears when you point at it or type in it."))
            { PointsAt = ".cn-input--subtle" },
        ],
    };

    private readonly Line[] _lines =
    [
        new("ART-014", "Kabel van twee meter"),
        new("ART-027", "Adapter voor een scherm"),
    ];

    private string? _name;
    private string? _reference = "PO-2026-118";
    private string? _contact;
    private string? _note = "Levering aan de achterkant.\nBel een kwartier vooraf.";

    private sealed class Line(string article, string description)
    {
        public string Article { get; } = article;
        public string? Description { get; set; } = description;
    }
}
