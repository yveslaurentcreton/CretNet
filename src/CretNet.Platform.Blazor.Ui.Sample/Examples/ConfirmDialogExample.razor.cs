using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Dialogs;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using CretNet.Platform.Blazor.Ui.Toasts;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ConfirmDialogExample
{
    private const string SendButton = ".example-send";
    private const string DeleteButton = ".example-delete";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnconfirmdialog",
        Controls = [typeof(CnConfirmDialog)],
        Example = typeof(ConfirmDialogExample),
        Title = new("Bevestigen", "Confirmation"),
        Purpose = new(
            "Het scherm stelt een korte vraag vóór een actie doorgaat, met een duidelijk ja of nee.",
            "The screen asks a short question before an action goes ahead, with a clear yes or no."),
        Features =
        [
            new("ask", new("De vraag", "The question"), new(
                "Een klein venster met een titel, wat er gaat gebeuren en twee knoppen. De actie gaat pas door als je bevestigt.",
                "A small window with a title, what is about to happen and two buttons. The action only goes ahead when you confirm."))
            { Steps = [GalleryStep.Click(SendButton)], PointsAt = ".cn-dialog-body", Height = 240, ForMocks = true },
            new("destructive", new("Rode knop", "Red button"), new(
                "Voor een actie die je niet kan terugdraaien, kan de knop om te bevestigen helemaal rood zijn.",
                "For an action you cannot undo, the button that confirms can be solid red."))
            { Steps = [GalleryStep.Click(DeleteButton)], PointsAt = ".cn-btn--solid", Height = 240, ForMocks = true },
            new("labels", new("Eigen knopteksten", "Own button texts"), new(
                "Standaard staat er Ja en Nee. Een scherm kan de actie zelf op de knoppen zetten, zoals Verwijderen en Behouden.",
                "By default the buttons say Yes and No. A screen can put the action itself on them, such as Delete and Keep."))
            { Steps = [GalleryStep.Click(DeleteButton)], PointsAt = ".cn-dialog-footer .cn-btn", Height = 240 },
            new("no", new("Wat als nee telt", "What counts as no"), new(
                "De linkse knop, het kruisje en een klik naast het venster tellen als nee. Er gebeurt dan niets.",
                "The left button, the cross and a click beside the window count as no. Nothing happens then."))
            { Steps = [GalleryStep.Click(SendButton)], PointsAt = ".cn-dialog-header .cn-btn, .cn-dialog-footer .cn-btn:first-child", Height = 240 },
            new("size", new("Klein venster", "Small window"), new(
                "Een bevestiging is 440 pixels breed, smaller dan een gewoon venster. Een lange vraag loopt door op de volgende regel.",
                "A confirmation is 440 pixels wide, narrower than an ordinary window. A long question continues on the next line."))
            { Steps = [GalleryStep.Click(DeleteButton)], PointsAt = ".cn-dialog", Height = 240 },
        ],
    };

    [Inject] private CnDialogService Dialogs { get; set; } = default!;

    [Inject] private CnToastService Toasts { get; set; } = default!;

    private async Task SendAsync()
    {
        var confirmed = await Dialogs.ConfirmAsync("Factuur versturen", "Factuur 2026-012 gaat per mail naar Contoso.");
        Tell(confirmed, "Factuur verstuurd");
    }

    private async Task DeleteAsync()
    {
        var confirmed = await Dialogs.ConfirmAsync(
            "Factuur verwijderen", "Factuur 2026-012 en haar drie lijnen verdwijnen voorgoed.", "Verwijderen", "Behouden", destructive: true);
        Tell(confirmed, "Factuur verwijderd");
    }

    private void Tell(bool confirmed, string done)
    {
        if (confirmed)
        {
            Toasts.Success(done);
        }
        else
        {
            Toasts.Information("Er is niets gebeurd");
        }
    }
}
