using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using CretNet.Platform.Blazor.Ui.Toasts;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ActionMenuExample
{
    private const string MoreButton = ".example-more > .cn-btn";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnactionmenu",
        Controls = [typeof(CnActionMenu), typeof(CnActionMenuItem), typeof(CnActionMenuSeparator)],
        Example = typeof(ActionMenuExample),
        Title = new("Menu", "Menu"),
        Purpose = new(
            "Een menu bundelt acties die je minder vaak nodig hebt achter één knop.",
            "A menu puts actions you need less often together behind one button."),
        Features =
        [
            new("open", new("Openen", "Opening"), new(
                "Een klik op de knop toont de acties eronder. Is er onderaan te weinig plaats, dan opent het menu erboven.",
                "A click on the button shows the actions below it. When there is too little room below, the menu opens above it."))
            { Steps = [GalleryStep.Click(MoreButton)], PointsAt = ".cn-action-menu__list", Height = 250, ForMocks = true },
            new("choose", new("Kiezen", "Choosing"), new(
                "Een klik op een actie sluit het menu en voert ze uit. Klik je ernaast, dan sluit het menu gewoon.",
                "A click on an action closes the menu and carries it out. Click beside it and the menu simply closes."))
            { Steps = [GalleryStep.Click(MoreButton), GalleryStep.Click(".cn-action-menu__item")], PointsAt = ".cn-toast" },
            new("disabled", new("Niet beschikbaar", "Not available"), new(
                "Een actie die nu niet kan, is grijs en kan een korte reden tonen. Een klik erop doet niets.",
                "An action that is not possible now is grey and can show a short reason. Clicking it does nothing."))
            { Steps = [GalleryStep.Click(MoreButton)], PointsAt = ".is-disabled:has(.cn-action-menu__reason)", Height = 250 },
            new("busy", new("Bezig", "Busy"), new(
                "Een actie die nog loopt, toont een draaiend rondje en reageert zolang niet.",
                "An action that is still running shows a spinning circle and does not respond meanwhile."))
            { Steps = [GalleryStep.Click(MoreButton)], PointsAt = ".cn-action-menu__item[aria-busy]", Height = 250 },
            new("groups", new("Groepen", "Groups"), new(
                "Een dunne lijn scheidt acties die niet bij elkaar horen.",
                "A thin line separates actions that do not belong together."))
            { Steps = [GalleryStep.Click(MoreButton)], PointsAt = ".cn-action-menu__separator", Height = 250 },
            new("danger", new("Rode actie", "Red action"), new(
                "Een actie die iets weghaalt, kan rood zijn, zodat je ze niet per ongeluk kiest.",
                "An action that takes something away can be red, so you do not pick it by accident."))
            { Steps = [GalleryStep.Click(MoreButton)], PointsAt = ".cn-action-menu__item--danger", Height = 250 },
            new("keyboard", new("Toetsenbord", "Keyboard"), new(
                "Pijl omlaag opent het menu en gaat naar de volgende actie, Home en End naar de eerste en de laatste. Escape en Tab sluiten het.",
                "Arrow down opens the menu and moves to the next action, Home and End to the first and the last. Escape and Tab close it."))
            { Steps = [GalleryStep.Press(MoreButton, "ArrowDown")], PointsAt = ".cn-action-menu__item:first-child", Height = 250 },
            new("icon-only", new("Alleen een icoon", "Icon only"), new(
                "Waar weinig plaats is, zoals in een rij, blijven enkel de puntjes over. De naam staat dan in de tooltip.",
                "Where room is short, such as in a row, only the dots remain. The name is then in the tooltip."))
            { PointsAt = ".cn-attn:first-child .cn-btn" },
            new("on-top", new("Nooit afgekapt", "Never cut off"), new(
                "Het menu ligt boven alles. Ook in een lijst die schuift, zie je het helemaal, en het beweegt mee met zijn knop.",
                "The menu lies on top of everything. In a scrolling list too you see all of it, and it moves along with its button."))
            { Variant = "row", Steps = [GalleryStep.Click(".cn-attn .cn-btn")], PointsAt = ".cn-action-menu__list", Height = 250 },
            new("align-left", new("Links uitgelijnd", "Aligned left"), new(
                "Het menu staat gelijk met de rechterkant van zijn knop. Voor een knop links op het scherm kan dat ook de linkerkant zijn.",
                "The menu lines up with the right side of its button. For a button on the left of the screen that can be the left side."))
            { Steps = [GalleryStep.Click(".example-new > .cn-btn")], PointsAt = ".cn-action-menu__list", ForMocks = true },
            new("button", new("Eigen knop", "Own button"), new(
                "Standaard staan er drie puntjes en het woord Meer. Een scherm kan een andere tekst, een ander icoon en een andere rol kiezen.",
                "By default there are three dots and the word More. A screen can choose another text, icon and role."))
            { PointsAt = ".example-new > .cn-btn" },
            new("off", new("Menu uit", "Menu off"), new(
                "Valt er niets te kiezen, dan staat de knop uit en opent het menu niet.",
                "When there is nothing to choose, the button is off and the menu does not open."))
            { PointsAt = ".cn-btn[disabled]" },
        ],
    };

    private static readonly IReadOnlyList<SampleInvoice> Invoices = SampleInvoices.Page(new(null, 1, 6, null, false)).Items;

    [Parameter] public string? Variant { get; set; }

    [Inject] private CnToastService Toasts { get; set; } = default!;

    private void Show(string what) => Toasts.Success(what);
}
