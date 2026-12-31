using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Dialogs;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using CretNet.Platform.Blazor.Ui.Toasts;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class DialogExample
{
    private const string NewButton = ".example-new";
    private const string SaveButton = ".cn-dialog-footer .cn-btn--accent";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cndialoghost",
        Controls = [typeof(CnDialogHost), typeof(CnDialogFooter)],
        Example = typeof(DialogExample),
        Title = new("Venster", "Dialog"),
        Purpose = new(
            "Een venster komt boven de pagina, om iets toe te voegen, te wijzigen of op te zoeken zonder het scherm te verlaten.",
            "A window comes over the page, to add, change or look something up without leaving the screen."),
        Features =
        [
            new("open", new("Openen", "Opening"), new(
                "Het venster komt in het midden, met bovenaan een titel. De pagina erachter wordt donker en wacht tot je klaar bent.",
                "The window appears in the middle, with a title at the top. The page behind it turns dark and waits until you are done."))
            { Steps = [GalleryStep.Click(NewButton)], PointsAt = ".cn-dialog-title", Height = 300, ForMocks = true },
            new("close", new("Sluiten zonder opslaan", "Closing without saving"), new(
                "Annuleren, het kruisje en een klik naast het venster doen hetzelfde. Wat je invulde, wordt niet bewaard.",
                "Cancel, the cross and a click beside the window do the same. What you filled in is not saved."))
            { Steps = [GalleryStep.Click(NewButton)], PointsAt = ".cn-dialog-header .cn-btn, .cn-dialog-footer .cn-btn:first-child", Height = 300 },
            new("footer", new("Vaste knoppen", "Fixed buttons"), new(
                "Rechts onderaan staan Annuleren, Opslaan en openen en Opslaan, altijd in die volgorde.",
                "At the bottom right are Cancel, Save and open and Save, always in that order."))
            { Steps = [GalleryStep.Click(NewButton)], PointsAt = ".cn-dialog-footer", Height = 300 },
            new("save-open", new("Opslaan en openen", "Save and open"), new(
                "Deze knop bewaart en brengt je meteen naar de pagina van wat je maakte. Ze staat er alleen als er zo'n pagina is.",
                "This button saves and takes you straight to the page of what you made. It is only there when such a page exists."))
            { Steps = [GalleryStep.Click(NewButton)], PointsAt = ".cn-dialog-footer .cn-btn:nth-child(2)", Height = 300 },
            new("two-buttons", new("Alleen opslaan", "Save only"), new(
                "Is er geen pagina om naartoe te gaan, dan staan er twee knoppen. Zo dient hetzelfde venster om toe te voegen en te wijzigen.",
                "When there is no page to go to, there are two buttons. That way one window serves both to add and to change."))
            { Steps = [GalleryStep.Click(".example-edit")], PointsAt = ".cn-dialog-footer", Height = 330 },
            new("incomplete", new("Nog niet volledig", "Not complete yet"), new(
                "Zolang er iets ontbreekt, zoals hier de naam, kan je niet opslaan. Annuleren blijft werken.",
                "As long as something is missing, such as the name here, you cannot save. Cancel keeps working."))
            {
                Steps = [GalleryStep.Click(NewButton), GalleryStep.Type(".cn-dialog .cn-input", "")],
                PointsAt = ".cn-dialog-footer .cn-btn[disabled]",
                Height = 300,
            },
            new("saving", new("Bezig met opslaan", "Saving"), new(
                "Tijdens het opslaan staan de knoppen onderaan uit, zodat je niets dubbel bewaart.",
                "While saving, the buttons at the bottom are off, so you save nothing twice."))
            { Steps = [GalleryStep.Click(NewButton), GalleryStep.Click(SaveButton)], PointsAt = SaveButton, Height = 300 },
            new("width", new("Breedte", "Width"), new(
                "Een venster is 560 pixels breed, tenzij een scherm iets anders kiest. Op een klein scherm vult het de breedte.",
                "A window is 560 pixels wide, unless a screen chooses otherwise. On a small screen it fills the width."))
            { Steps = [GalleryStep.Click(".example-wide")], PointsAt = ".cn-dialog", Height = 300 },
            new("long", new("Lange inhoud", "Long content"), new(
                "Past niet alles op het scherm, dan schuift alleen het midden. De titel en de knoppen blijven staan.",
                "When not everything fits on the screen, only the middle scrolls. The title and the buttons stay in place."))
            { Steps = [GalleryStep.Click(NewButton)], PointsAt = ".cn-dialog-body", Height = 300 },
            new("phone", new("Op een telefoon", "On a phone"), new(
                "Daar komt het venster van onderen, bij je duim, en het blijft boven het toetsenbord. Trek het aan de titel naar beneden om het te sluiten. Maak dit scherm smal om het te zien.",
                "There the window comes from below, near your thumb, and it stays above the keyboard. Pull it down by its title to close it. Make this screen narrow to see it."))
            { Steps = [GalleryStep.Click(NewButton)], PointsAt = ".cn-dialog-header", Height = 300 },
            new("broken", new("Als er iets misgaat", "When something goes wrong"), new(
                "Gaat er in een venster iets mis, dan zegt dat venster het. Het kruisje werkt nog, en de pagina erachter merkt er niets van.",
                "When something goes wrong in a window, that window says so. Its cross still works, and the page behind it notices nothing."))
            { Steps = [GalleryStep.Click(".example-broken")], PointsAt = ".cn-broke", Height = 360 },
            new("stacked", new("Venster op een venster", "Window on a window"), new(
                "Een venster kan er nog een openen, zoals een bevestiging. Sluit je dat, dan sta je weer in het eerste.",
                "A window can open another one, such as a confirmation. Close that and you are back in the first."))
            {
                Steps = [GalleryStep.Click(".example-edit"), GalleryStep.Click(".cn-dialog-body .cn-btn--danger")],
                PointsAt = ".cn-overlay + .cn-overlay .cn-dialog",
                Height = 330,
            },
        ],
    };

    [Inject] private CnDialogService Dialogs { get; set; } = default!;

    [Inject] private CnToastService Toasts { get; set; } = default!;

    private Task AddAsync() => OpenAsync("Nieuwe offerte");

    private Task EditAsync() => OpenAsync("Offerte bewerken", isNew: false);

    private Task OpenWideAsync() => OpenAsync("Nieuwe offerte", width: "760px");

    private async Task OpenAsync(string title, bool isNew = true, string? width = null)
    {
        var parameters = new Dictionary<string, object>
        {
            [nameof(SampleDialog.IsNew)] = isNew,
            [nameof(SampleDialog.SaveTime)] = TimeSpan.FromSeconds(1.5),
        };
        if (await Dialogs.ShowAsync<SampleDialog, bool>(title, parameters, width))
        {
            Toasts.Success("Offerte bewaard");
        }
    }
}
