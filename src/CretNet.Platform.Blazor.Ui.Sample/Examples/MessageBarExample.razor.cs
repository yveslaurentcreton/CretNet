using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class MessageBarExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnmessagebar",
        Controls = [typeof(CnMessageBar)],
        Example = typeof(MessageBarExample),
        Title = new("Melding op de pagina", "Message on the page"),
        Purpose = new(
            "Deze melding zegt iets over wat op het scherm staat. Ze verdwijnt niet vanzelf, zoals een korte melding dat wel doet.",
            "This message says something about what is on the screen. It does not disappear by itself, as a toast does."),
        Features =
        [
            new("kinds", new("Drie soorten", "Three kinds"), new(
                "Rood is voor een fout, okergeel voor een waarschuwing en grijs voor informatie.",
                "Red is for an error, ochre for a warning and grey for information."))
            { PointsAt = ".cn-messagebar" },
            new("close", new("Sluiten", "Closing"), new(
                "Met het kruisje haal je de melding weg. Er blijft geen lege plaats over.",
                "The cross takes the message away. It leaves no empty space."))
            { Steps = [GalleryStep.Click(".example-error .cn-btn")] },
            new("stays", new("Zonder kruisje", "Without a cross"), new(
                "Een scherm kan het kruisje weglaten. De melding blijft dan staan tot het scherm ze zelf weghaalt.",
                "A screen can leave out the cross. The message then stays until the screen itself takes it away."))
            { PointsAt = ".cn-messagebar--warning" },
            new("appear", new("Verschijnen", "Appearing"), new(
                "Zonder tekst is er geen balk. Gaat er iets mis, dan verschijnt ze en leest een schermlezer ze meteen voor.",
                "Without a text there is no bar. When something goes wrong it appears, and a screen reader reads it out at once."))
            { Steps = [GalleryStep.Click(".example-save")], PointsAt = ".example-error" },
            new("long", new("Lange tekst", "Long text"), new(
                "Een lange tekst loopt door op de volgende regel. Het kruisje blijft rechts staan.",
                "A long text continues on the next line. The cross stays on the right."))
            { Steps = [GalleryStep.Click(".example-save")], PointsAt = ".example-error .cn-btn" },
            new("content", new("Knop of link", "Button or link"), new(
                "Na de tekst kan nog iets staan, zoals een knop of een link.",
                "Something else can follow the text, such as a button or a link."))
            { PointsAt = ".cn-messagebar--info .cn-btn" },
        ],
    };

    private string? _error = "Opslaan is niet gelukt.";

    private void Save() => _error =
        "Opslaan is niet gelukt. De vervaldatum ligt vóór de factuurdatum en op de tweede lijn ontbreekt het aantal. "
        + "Pas dat aan en sla opnieuw op.";
}
