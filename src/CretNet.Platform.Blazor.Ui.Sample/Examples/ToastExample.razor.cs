using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using CretNet.Platform.Blazor.Ui.Toasts;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ToastExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cntoasthost",
        Controls = [typeof(CnToastHost)],
        Example = typeof(ToastExample),
        Title = new("Korte melding", "Toast"),
        Purpose = new(
            "Een korte melding bevestigt wat je net deed en verdwijnt vanzelf. Je kan intussen gewoon verder werken.",
            "A toast confirms what you just did and disappears by itself. Meanwhile you simply go on working."),
        Features =
        [
            new("appear", new("Verschijnen", "Appearing"), new(
                "Na een actie schuift de melding binnen, boven de pagina. Onder de titel kan een regel uitleg staan.",
                "After an action the message slides in, on top of the page. A line of explanation can stand below the title."))
            { Variant = "live", Steps = [GalleryStep.Click(".example-save")], PointsAt = ".cn-toast", Height = 160, ForMocks = true },
            new("kinds", new("Vier soorten", "Four kinds"), new(
                "Ze staan voor gelukt, informatie, waarschuwing en fout. Je herkent ze aan het icoon en aan de kleur van de smalle rand.",
                "They stand for success, information, warning and error. You recognise them by the icon and the colour of the narrow edge."))
            { PointsAt = ".cn-toast-ico" },
            new("marks", new("Het teken van de stijl", "The mark of the look"), new(
                "Wat gelukt is, kan het teken krijgen dat ook elders zegt dat iets klaar is. Het tekent zich als de melding verschijnt.",
                "What succeeded can have the mark that says elsewhere that something is done. It draws itself when the message appears."))
            { Variant = "marks", PointsAt = ".cn-toast .cn-mark" },
            new("duration", new("Hoelang ze blijft", "How long it stays"), new(
                "Een melding blijft vijf seconden staan en een fout negen, tenzij een scherm iets anders kiest. Het streepje onderaan toont hoeveel tijd er nog is.",
                "A message stays for five seconds and an error for nine, unless a screen chooses otherwise. The stripe at the bottom shows how much time is left."))
            { PointsAt = ".cn-toast--error" },
            new("hover", new("Rustig lezen", "Reading at ease"), new(
                "Zolang je een melding aanwijst, blijft ze staan. Daarna loopt de resterende tijd verder.",
                "As long as you point at a message, it stays. After that the remaining time goes on."))
            { PointsAt = ".cn-toast:first-child" },
            new("close", new("Sluiten", "Closing"), new(
                "Met het kruisje sluit je een melding meteen.",
                "The cross closes a message at once."))
            { PointsAt = ".cn-toast-x" },
            new("action", new("Eén knop", "One button"), new(
                "Een melding kan één knop hebben, zoals Ongedaan maken. Een klik erop sluit de melding ook.",
                "A message can have one button, such as Undo. A click on it closes the message as well."))
            { Variant = "live", Steps = [GalleryStep.Click(".example-remove")], PointsAt = ".cn-toast-act", Height = 160 },
            new("queue", new("Veel tegelijk", "Many at once"), new(
                "Er staan er standaard hoogstens drie. De rest wacht zonder tijd te verliezen, en een klik op de teller sluit alles.",
                "By default there are three at most. The rest wait without losing time, and a click on the counter closes all."))
            { Variant = "live", Steps = [GalleryStep.Click(".example-five")], PointsAt = ".cn-toast-more", Height = 270, ForMocks = true },
            new("places", new("Zes plaatsen", "Six places"), new(
                "Rechtsonder is de standaard. De nieuwste melding staat altijd het dichtst bij de rand.",
                "Bottom right is the default. The newest message is always the one nearest to the edge."))
            { Variant = "places" },
        ],
    };

    private static readonly (CnToastPosition Position, string Name)[] Places =
    [
        (CnToastPosition.TopLeft, "Linksboven"),
        (CnToastPosition.TopCenter, "Middenboven"),
        (CnToastPosition.TopRight, "Rechtsboven"),
        (CnToastPosition.BottomLeft, "Linksonder"),
        (CnToastPosition.BottomCenter, "Middenonder"),
        (CnToastPosition.BottomRight, "Rechtsonder"),
    ];

    [Parameter] public string? Variant { get; set; }

    [Inject] private CnToastService Toasts { get; set; } = default!;

    private static void FillKinds(CnToastService toasts)
    {
        toasts.Success("Factuur bewaard", "2026-012 voor Contoso.");
        toasts.Information("Er is een nieuwe versie", "Ze staat klaar na het herladen.");
        toasts.Warning("Klant zonder mailadres", "De factuur is niet verstuurd.");
        toasts.Error("Opslaan is niet gelukt", "De vervaldatum ontbreekt.");
    }

    private static void FillPlace(CnToastService toasts)
    {
        toasts.Information("Vorige");
        toasts.Success("Nieuwste");
    }

    private void RemoveLine() => Toasts.Show(
        CnToastSeverity.Information, "Lijn verwijderd", "Laadpunt, 2 stuks.", actionLabel: "Ongedaan maken", action: RestoreLineAsync);

    private Task RestoreLineAsync()
    {
        Toasts.Success("Lijn teruggezet");
        return Task.CompletedTask;
    }

    private void RaiseFive()
    {
        for (var number = 1; number <= 5; number++)
        {
            Toasts.Success($"Factuur {number} van 5 verstuurd");
        }
    }
}
