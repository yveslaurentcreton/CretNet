using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ErrorBoundaryExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnerrorboundary",
        Controls = [typeof(CnErrorBoundary)],
        Example = typeof(ErrorBoundaryExample),
        Title = new("Als er iets misgaat", "When something goes wrong"),
        Purpose = new(
            "Houdt een fout op de plaats waar ze gebeurt. Zonder deze grens stopt een onverwachte fout de hele toepassing.",
            "Keeps an error to the place it happens in. Without this boundary an unexpected error stops the whole application."),
        Features =
        [
            new("page", new("Rond een pagina", "Around a page"), new(
                "De pagina maakt plaats voor wat er misging en een knop om ze opnieuw te openen. Het menu en de rest blijven werken. Ga je naar een andere pagina, dan is de melding vanzelf weg.",
                "The page makes room for what went wrong and a button that opens it again. The menu and the rest keep working. When you go to another page, the message is gone by itself."))
            { Variant = "broken", PointsAt = ".cn-broke" },
            new("answer", new("Geen antwoord", "No answer"), new(
                "Kwam er geen antwoord van de server, dan staat dat er, met wat je eraan kunt doen. De app kan voor elke fout eigen woorden kiezen, met een ICnErrorHandler.",
                "When the server did not answer, it says so, with what you can do about it. The application can choose words of its own for every error, with an ICnErrorHandler."))
            { Variant = "answer", PointsAt = ".cn-broke-title" },
            new("again", new("Opnieuw proberen", "Trying again"), new(
                "De knop opent wat er stond helemaal opnieuw.",
                "The button opens what was there anew."))
            { Variant = "broken", Steps = [GalleryStep.Click(".cn-broke .cn-btn")] },
            new("details", new("Voor wie het moet oplossen", "For whoever has to solve it"), new(
                "Onder \"Wat er misging\" staat de technische melding, zodat je die kunt doorgeven.",
                "Below \"What went wrong\" is the technical message, so that you can pass it on."))
            { Variant = "broken", PointsAt = ".cn-broke details" },
            new("compact", new("In een balk", "In a bar"), new(
                "Waar alleen plaats is voor een icoon, staat een rood driehoekje. De uitleg staat in de tooltip, en een klik probeert het opnieuw.",
                "Where there is only room for an icon, there is a red triangle. The explanation is in its tooltip, and a click tries again."))
            { Variant = "compact", PointsAt = ".cn-broke-sign" },
        ],
    };
}
