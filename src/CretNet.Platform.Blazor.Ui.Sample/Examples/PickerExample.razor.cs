using System.ComponentModel.DataAnnotations;
using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components.Forms;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class PickerExample
{
    private const string Field = ".example-document .cn-picker-input";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnpicker",
        Controls = [typeof(CnPicker)],
        Example = typeof(PickerExample),
        Title = new("Zoeken en kiezen", "Search and pick"),
        Purpose = new(
            "Eén ding kiezen uit een lange lijst, zoals een klant of een document. Je typt een stuk van de naam en kiest uit wat er verschijnt.",
            "Picking one thing from a long list, such as a customer or a document. You type a part of the name and pick from what appears."),
        Features =
        [
            new("open", new("Openen", "Opening"), new(
                "Klik in het veld en de eerste resultaten staan er al, hoogstens vijftien. Is er onder het veld te weinig plaats, dan opent de lijst erboven.",
                "Click in the field and the first results are there already, fifteen at most. When there is too little room below the field, the list opens above it."))
            { Steps = [GalleryStep.Click(Field)], PointsAt = ".cn-picker-dropdown", Height = 390, ForMocks = true },
            new("type", new("Typen", "Typing"), new(
                "Typ een stuk van de naam. De lijst past zich aan zodra je even stopt.",
                "Type a part of the name. The list adapts as soon as you pause."))
            { Steps = [GalleryStep.Type(Field, "north")], PointsAt = ".example-document .cn-picker-inputwrap" },
            new("result", new("Tweede regel en label", "Second line and badge"), new(
                "Onder de naam van een resultaat kan een tweede regel staan, en rechts een label. Hier zijn dat de klant en de status.",
                "Below the name of a result there can be a second line, and a badge at the right. Here those are the customer and the status."))
            { Steps = [GalleryStep.Click(Field)], PointsAt = ".cn-picker-option:nth-child(2)", Height = 390 },
            new("recent", new("Recent bovenaan", "Recent ones first"), new(
                "Houdt de app bij wat je onlangs gebruikte, dan staat dat in een eigen groep bovenaan. Zodra je typt, vallen de groepen weg.",
                "When the application remembers what you used recently, that comes first in a group of its own. As soon as you type, the groups are gone."))
            { Steps = [GalleryStep.Click(Field)], PointsAt = ".cn-picker-group:first-child", Height = 390 },
            new("keyboard", new("Met het toetsenbord", "With the keyboard"), new(
                "Pijl omlaag opent de lijst en gaat naar het volgende resultaat. Enter kiest het gekleurde resultaat, Escape sluit de lijst.",
                "Arrow down opens the list and goes to the next result. Enter picks the coloured result, Escape closes the list."))
            { Steps = [GalleryStep.Press(Field, "ArrowDown"), GalleryStep.Press(Field, "ArrowDown"), GalleryStep.Press(Field, "ArrowDown")], PointsAt = ".cn-picker-option--active", Height = 390 },
            new("change", new("Iets anders kiezen", "Picking something else"), new(
                "Staat er al iets in het veld, dan toont de lijst toch alle resultaten. Je huidige keuze is gekleurd.",
                "When the field already holds something, the list still shows all results. Your current choice is coloured."))
            { Steps = [GalleryStep.Click(".example-invoice .cn-picker-input")], PointsAt = ".cn-picker-option--selected", Height = 410 },
            new("leave", new("Toch niet kiezen", "Not picking after all"), new(
                "Druk op Escape of klik ergens anders. Wat je getypt had, verdwijnt en de vorige keuze staat er weer.",
                "Press Escape or click somewhere else. What you had typed disappears and the previous choice is back."))
            { PointsAt = ".example-invoice .cn-picker-inputwrap" },
            new("clear", new("Wissen", "Clearing"), new(
                "Het kruisje maakt het veld leeg. Alleen de tekst weghalen volstaat niet, want dan komt de vorige keuze terug.",
                "The cross empties the field. Only removing the text is not enough, because then the previous choice comes back."))
            { Steps = [GalleryStep.Click(".example-invoice .cn-picker-btn:first-child")], PointsAt = ".example-invoice .cn-picker-inputwrap" },
            new("none", new("Niets gevonden", "Nothing found"), new(
                "Is er geen resultaat, dan zegt de lijst dat. De knoppen onderaan blijven staan, zodat je uitgebreid kunt zoeken of iets nieuws kunt maken.",
                "When there is no result, the list says so. The buttons at the bottom stay, so you can do an advanced search or make something new."))
            { Steps = [GalleryStep.Type(Field, "zzz")], PointsAt = ".cn-picker-empty" },
            new("no-answer", new("Geen antwoord", "No answer"), new(
                "Kwam er geen antwoord, dan zegt de lijst dat. Typ verder of open ze opnieuw, en ze zoekt nog eens.",
                "When there was no answer, the list says so. Type on or open it again, and it searches once more."))
            { Steps = [GalleryStep.Click(".example-broken .cn-picker-input")], PointsAt = ".cn-picker-failed", Height = 200 },
            new("add", new("Iets nieuws maken", "Making something new"), new(
                "De knop \"Nieuw…\" onderaan de lijst opent een venster van de app. Wat je daar bewaart, is meteen gekozen.",
                "The button \"Nieuw…\" (New) at the bottom of the list opens a dialog of the application. What you save there is picked at once."))
            { Steps = [GalleryStep.Click(Field), GalleryStep.Click(".cn-picker-foot-btn:last-child")], PointsAt = ".cn-dialog", Height = 260 },
            new("advanced", new("Vergrootglas", "Magnifier"), new(
                "Het vergrootglas opent een venster met een volledige lijst, net als \"Uitgebreid zoeken…\" onderaan de resultaten. Niet elk veld heeft er een.",
                "The magnifier opens a dialog with a full list, just as \"Uitgebreid zoeken…\" (Advanced search) below the results. Not every field has one."))
            { Steps = [GalleryStep.Click(".example-document .cn-picker-btn:last-child")], PointsAt = ".cn-dialog", Height = 440 },
            new("template", new("Andere weergave", "Another look"), new(
                "De app kan een resultaat ook anders tonen, zoals een persoon met een avatar.",
                "The application can also show a result in another way, such as a person with an avatar."))
            { Steps = [GalleryStep.Click(".example-contact .cn-picker-input")], PointsAt = ".cn-picker-option:first-child", Height = 220 },
            new("error", new("Foutmelding", "Error message"), new(
                "Een vergeten of verkeerde keuze krijgt een rode rand, met de uitleg eronder.",
                "A forgotten or wrong choice gets a red border, with the explanation below it."))
            { Steps = [GalleryStep.Click(".example-check")], PointsAt = ".example-document .cn-field-error" },
            new("locked", new("Niet te wijzigen", "Not to be changed"), new(
                "Alleen lezen en uitgeschakeld tonen de keuze zonder kruisje of vergrootglas, en de lijst gaat niet open. Uitgeschakeld is bleker.",
                "Read-only and disabled show the choice without a cross or a magnifier, and the list does not open. Disabled is paler."))
            { PointsAt = ".cn-picker-inputwrap--readonly, .cn-picker-inputwrap--disabled" },
        ],
    };

    private static readonly CnPickerItem Chosen = SampleInvoices.Find("2026-010")[0];

    private static readonly string[] UsedRecently = ["2026-011", "2026-009"];

    private static readonly CnPickerItem[] Contacts =
    [
        new(new Guid(1, 1, 0, new byte[8]), "Megan Bowen", "Contoso"),
        new(new Guid(2, 1, 0, new byte[8]), "Alex Wilber", "Fabrikam"),
        new(new Guid(3, 1, 0, new byte[8]), "Adele Vance", "Northwind Traders"),
    ];

    private readonly Link _link = new();
    private EditContext _form = default!;
    private Guid? _invoice = Chosen.Id;
    private Guid? _contact;

    protected override void OnInitialized() => _form = new EditContext(_link);

    private static Task<IReadOnlyList<CnPickerItem>> NoAnswerAsync(string? search) => throw new HttpRequestException("Failed to fetch");

    private static Task<IReadOnlyList<CnPickerItem>> FindAsync(string? search) =>
        Task.FromResult<IReadOnlyList<CnPickerItem>>(
            [.. SampleInvoices.Find(search).Select(item => item with { Recent = UsedRecently.Contains(item.Label) })]);

    private static Task<IReadOnlyList<CnPickerItem>> FindContactsAsync(string? search) =>
        Task.FromResult<IReadOnlyList<CnPickerItem>>(
            [.. Contacts.Where(contact => search is null || CnGridPage.Matches(search, contact.Label, contact.Context))]);

    private static Task<string?> LabelOfAsync(Guid id) =>
        Task.FromResult(SampleInvoices.Find(null).FirstOrDefault(item => item.Id == id)?.Label);

    private async Task<CnPickerItem?> AddAsync()
    {
        var saved = await Dialogs.ShowAsync<SampleDialog, bool>("Nieuw document", width: "480px");
        return saved ? new CnPickerItem(new Guid(14, 2, 0, new byte[8]), "Offerte 2026-014") : null;
    }

    private sealed class Link
    {
        [Required(ErrorMessage = "Kies een document.")]
        public Guid? DocumentId { get; set; }
    }
}
