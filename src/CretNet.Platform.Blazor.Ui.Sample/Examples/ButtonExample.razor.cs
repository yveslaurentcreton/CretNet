using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ButtonExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnbutton",
        Controls = [typeof(CnButton)],
        Example = typeof(ButtonExample),
        Title = new("Knop", "Button"),
        Purpose = new(
            "Elke knop in de app. De rol zegt hoe belangrijk of hoe riskant de actie is.",
            "Every button in the application. The role says how important or how risky the action is."),
        Features =
        [
            new("roles", new("Vier rollen", "Four roles"), new(
                "Accent is de ene hoofdactie van een scherm. Neutraal en subtiel zijn voor de rest, gevaar voor wat iets weghaalt.",
                "Accent is the one main action of a screen. Neutral and subtle serve the rest, danger is for what takes something away."))
            { PointsAt = ".cn-btn--accent, .cn-btn--neutral:not(.cn-btn--dashed):not(.cn-btn--icononly), .cn-btn--subtle, .cn-btn--danger" },
            new("icon", new("Icoon", "Icon"), new(
                "Vóór of achter de tekst, of zonder tekst. Een knop met alleen een icoon krijgt een titel als tooltip en voor een schermlezer.",
                "Before or after the text, or without text. A button with only an icon gets a title as its tooltip and for a screen reader."))
            { PointsAt = ".cn-btn--icononly, .cn-btn:has(svg)" },
            new("dashed", new("Stippellijn", "Dashed"), new(
                "Voor iets toevoegen onder een lijst, zoals een lijn op een document.",
                "For adding something below a list, such as a line on a document."))
            { PointsAt = ".cn-btn--dashed" },
            new("busy", new("Bezig", "Busy"), new(
                "Zolang de actie loopt, is de knop uit en kan de tekst veranderen. Een tweede klik doet dus niets dubbel.",
                "While the action runs the button is off and its text can change, so a second click does nothing twice."))
            { Steps = [GalleryStep.Click(".example-save")], PointsAt = ".example-save" },
            new("thumb", new("Bij je duim", "Near your thumb"), new(
                "De ene knop waar een scherm voor dient, kan op een telefoon bij je duim liggen: met alleen zijn icoon in de hoek, of breed onderaan. Op een breder scherm staat hij gewoon op zijn plaats. Maak dit scherm smal om het te zien.",
                "The one button a screen is for can lie near your thumb on a phone: in the corner with only its icon, or wide at the bottom. On a wider screen it simply stands in its place. Make this screen narrow to see it."))
            { Variant = "thumb", PointsAt = ".cn-btn--thumb" },
            new("disabled", new("Niet beschikbaar", "Not available"), new(
                "De knop blijft zichtbaar maar reageert niet. Een titel kan zeggen waarom.",
                "The button stays visible but does not respond. A title can say why."))
            { PointsAt = ".cn-btn[disabled]" },
        ],
    };

    [Parameter] public string? Variant { get; set; }

    private static Task SaveAsync() => Task.Delay(1500);
}
