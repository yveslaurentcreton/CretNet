using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Notifications;
using CretNet.Platform.Blazor.Ui.Resources;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using CretNet.Platform.Blazor.Ui.Toasts;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class NotificationsExample
{
    private const string FirstRead = ".cn-nc-row + .cn-nc-group + .cn-nc-row .cn-nc-copy";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnnotificationbell",
        Controls = [typeof(CnNotificationBell), typeof(CnNotificationCenter)],
        Example = typeof(NotificationsExample),
        Title = new("Inbox", "Inbox"),
        Purpose = new(
            "De inbox bewaart wat er gebeurde terwijl je iets anders deed. Een melding blijft staan tot je ze opbergt.",
            "The inbox keeps what happened while you were doing something else. A notification stays until you put it away."),
        Features =
        [
            new("bell", new("Bel met teller", "Bell with a counter"), new(
                "Het getal toont hoeveel je nog niet gelezen hebt, tot 99+. Het vernieuwt vanzelf, standaard om de dertig seconden.",
                "The number shows how much you have not read yet, up to 99+. It renews itself, every thirty seconds by default."))
            { PointsAt = ".cn-bell-badge" },
            new("panel", new("Openen", "Opening"), new(
                "Een klik op de bel schuift de inbox van rechts over de pagina. Het kruisje of een klik ernaast sluit ze.",
                "A click on the bell slides the inbox over the page from the right. The cross or a click beside it closes it."))
            { Variant = "panel", Steps = [GalleryStep.Click(".cn-bell")], PointsAt = ".cn-panel", Height = 590, ForMocks = true },
            new("groups", new("Nieuw en eerder", "New and earlier"), new(
                "Wat je nog niet las, staat bovenaan, vet en met een gekleurde rand. Daaronder komt wat je al las.",
                "What you have not read is at the top, in bold and with a coloured edge. Below it comes what you have read."))
            { PointsAt = ".unread .cn-nc-title" },
            new("kind", new("Soort", "Kind"), new(
                "Het ronde icoon zegt of iets lukte, misging, een waarschuwing is of gewoon nieuws.",
                "The round icon says whether something succeeded, failed, is a warning or is simply news."))
            { PointsAt = ".cn-nc-av" },
            new("subject", new("Waarover het gaat", "What it is about"), new(
                "Heeft de toepassing een icoon voor waar een melding over gaat, dan staat dat er in de plaats, hetzelfde als elders. Wat misging, staat dan in het rood.",
                "When the application has an icon for what a notification is about, that one stands there instead, the same as elsewhere. What failed is then in red."))
            { Variant = "subject", PointsAt = ".cn-nc-row > .cn-icon" },
            new("origin", new("Herkomst en tijd", "Origin and time"), new(
                "Onderaan elke melding staat waar ze vandaan komt en hoelang het geleden is.",
                "At the bottom of each notification you see where it comes from and how long ago it was."))
            { PointsAt = ".cn-nc-meta" },
            new("mark", new("Gelezen of niet", "Read or not"), new(
                "Een klik op het bolletje zet een melding op gelezen. Wijs een gelezen melding aan om ze weer op ongelezen te zetten.",
                "A click on the dot marks a notification as read. Point at one you have read to mark it as unread again."))
            { Steps = [GalleryStep.Click(".unread .cn-nc-dot")], PointsAt = FirstRead },
            new("archive", new("Opbergen", "Archiving"), new(
                "Wijs een melding aan en klik op het doosje om ze naar het archief te brengen. Terughalen kan niet.",
                "Point at a notification and click the box to move it to the archive. It cannot be brought back."))
            { Steps = [GalleryStep.Click(".cn-nc-arch"), GalleryStep.Click(".cn-nc-chip:nth-child(4)")], PointsAt = ".cn-nc-copy" },
            new("open", new("Melding openen", "Opening one"), new(
                "Een klik op de melding zelf brengt je naar de pagina waarover ze gaat, als die er is. Ze is dan meteen gelezen.",
                "A click on the notification itself takes you to the page it is about, if there is one. It is then read at once."))
            { Steps = [GalleryStep.Click(".unread .cn-nc-copy")], PointsAt = FirstRead },
            new("all-read", new("Alles gelezen", "All read"), new(
                "Hiermee zet je alles in één keer op gelezen. De teller op de bel verdwijnt.",
                "This marks everything as read in one go. The counter on the bell disappears."))
            { Steps = [GalleryStep.Click(".cn-nc-allread")], PointsAt = ".cn-bell" },
            new("filter", new("Filteren", "Filter"), new(
                "Toon alles, alleen wat je niet las, alleen wat een actie vraagt, of het archief. Bij ongelezen en actie staat hoeveel het er zijn.",
                "Show everything, only what you have not read, only what asks for an action, or the archive. Unread and action show how many there are."))
            { Steps = [GalleryStep.Click(".cn-nc-chip:nth-child(2)")], PointsAt = ".cn-nc-chips" },
            new("action", new("Actie nodig", "Action needed"), new(
                "Sommige meldingen vragen nog iets van jou. Dat label blijft staan, ook als je ze gelezen hebt.",
                "Some notifications still ask something of you. That label stays, also when you have read them."))
            { Steps = [GalleryStep.Click(".cn-nc-chip:nth-child(3)")], PointsAt = ".cn-nc-act" },
            new("older", new("Oudere meldingen", "Older notifications"), new(
                "Je ziet eerst de recentste. Met de knop onderaan komt er telkens een deel bij.",
                "You see the most recent first. The button at the bottom adds another part each time."))
            { Steps = [GalleryStep.Click(".cn-nc-more")], PointsAt = ".cn-nc-row:nth-last-child(-n + 2) .cn-nc-copy" },
            new("empty", new("Niets te zien", "Nothing to see"), new(
                "Is er niets, dan staat dat er in een paar woorden. De tekst past bij de filter die je koos.",
                "When there is nothing, a few words say so. The text suits the filter you chose."))
            { Steps = [GalleryStep.Click(".cn-nc-chip:nth-child(4)")], PointsAt = ".cn-nc-empty strong" },
            new("failed", new("Laden mislukt", "Loading failed"), new(
                "Lukt het laden niet, dan staat de reden erbij en kan je het opnieuw proberen.",
                "When loading fails, the reason is given and you can try again."))
            { Variant = "failed", PointsAt = ".cn-nc-empty .cn-nc-more" },
        ],
    };

    [Parameter] public string? Variant { get; set; }

    [Inject] private CnToastService Toasts { get; set; } = default!;

    [Inject] private ICnNotificationClient Client { get; set; } = default!;

    protected override void OnInitialized()
    {
        if (Client is not SampleNotifications sample)
        {
            return;
        }

        sample.StartAgain();
        if (Variant == "failed")
        {
            sample.FailNext();
        }
    }

    // The usual text counts from this moment; a fixed one keeps the page the same.
    private static string When(DateTimeOffset moment)
    {
        var elapsed = SampleNotifications.Now - moment;
        return elapsed.TotalHours switch
        {
            < 1 => CnLabels.Format(CnLabels.MinutesAgo, elapsed.Minutes),
            < 24 => CnLabels.Format(CnLabels.HoursAgo, elapsed.Hours),
            < 48 => CnLabels.Yesterday,
            _ => CnLabels.Format(CnLabels.DaysAgo, elapsed.Days),
        };
    }

    private static CnIconKind? Subject(CnNotificationItem item) => item.Category switch
    {
        "Bank" => CnIconKind.Bank,
        "Verkoop" => CnIconKind.DocumentTag,
        "Aankoop" => CnIconKind.Truck,
        _ => null,
    };

    private static CnIconAreas Areas { get; } = new(new Dictionary<CnIconKind, string>
    {
        [CnIconKind.Bank] = "money",
        [CnIconKind.DocumentTag] = "sales",
        [CnIconKind.Truck] = "purchase",
    });

    private void Open(CnNotificationItem item) => Toasts.Information(item.Title, "Hier opent de pagina van deze melding.");
}
