using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class RichTextBoxExample
{
    private const string Closed = ".cn-rtb-closed";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnrichtextbox",
        Controls = [typeof(CnRichTextBox)],
        Example = typeof(RichTextBoxExample),
        Title = new("Berichtveld", "Message box"),
        Purpose = new(
            "Een plaats om een bericht of een opmerking te schrijven, meestal onder een gesprek. Ze neemt pas ruimte in als je ze gebruikt.",
            "A place to write a message or a comment, usually below a conversation. It only takes up room when you use it."),
        Features =
        [
            new("closed", new("Gesloten", "Closed"), new(
                "Eén regel met een korte tekst die zegt wat je hier kunt doen.",
                "One line with a short text that says what you can do here."))
            { PointsAt = ".cn-rtb" },
            new("open", new("Openen", "Opening"), new(
                "Klik in het veld of ga er met Tab naartoe. De editor gaat open en de cursor staat er al in.",
                "Click in the box or go there with Tab. The editor opens with the cursor already in it."))
            { Steps = [GalleryStep.Click(Closed)], PointsAt = ".cn-rtb", ForMocks = true },
            new("formatting", new("Opmaak", "Formatting"), new(
                "Dezelfde werkbalk en dezelfde regels als de editor hierboven.",
                "The same toolbar and the same rules as the editor above."))
            { Steps = [GalleryStep.Click(Closed)], PointsAt = ".rte-toolbar" },
            new("post", new("Plaatsen", "Posting"), new(
                "De knop werkt pas als er tekst staat. Na het plaatsen gaat het veld weer dicht en is het leeg.",
                "The button only works once there is text. After posting the box closes again and is empty."))
            { Steps = [GalleryStep.Click(Closed)], PointsAt = ".cn-rtb-foot .cn-btn--accent" },
            new("shortcut", new("Ctrl+Enter", "Ctrl+Enter"), new(
                "Plaatst het bericht zonder de muis.",
                "Posts the message without the mouse."))
            { Steps = [GalleryStep.Click(Closed)], PointsAt = ".cn-rtb-foot small" },
            new("cancel", new("Annuleren", "Cancel"), new(
                "Sluit het veld en gooit de tekst weg, zonder het nog eens te vragen.",
                "Closes the box and throws the text away, without asking again."))
            { Steps = [GalleryStep.Click(Closed)], PointsAt = ".cn-rtb-foot .cn-btn--neutral" },
            new("posting", new("Bezig", "Busy"), new(
                "Zolang het bericht bewaard wordt, staan beide knoppen uit. Je plaatst dus niets dubbel.",
                "While the message is being saved both buttons are off, so you post nothing twice."))
            { Variant = "posting", Steps = [GalleryStep.Click(Closed)], PointsAt = ".cn-rtb-foot .cn-btn" },
        ],
    };

    private readonly List<string> _messages = ["<p>De rekken zijn aangekomen. Kunnen jullie ze <strong>vrijdag</strong> plaatsen?</p>"];
    private bool _posting;

    [Parameter] public string? Variant { get; set; }

    private async Task PostAsync(string message)
    {
        _posting = true;
        await Task.Delay(1000);
        _messages.Add(message);
        _posting = false;
    }
}
