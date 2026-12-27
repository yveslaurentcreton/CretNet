using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class CardExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cncard",
        Controls = [typeof(CnCard)],
        Example = typeof(CardExample),
        Title = new("Kaart", "Card"),
        Purpose = new(
            "Een vak dat bij elkaar houdt wat samenhoort. Een detailscherm bestaat meestal uit een paar kaarten.",
            "A box that holds together what belongs together. A detail screen usually consists of a few cards."),
        Features =
        [
            new("title", new("Titel", "Title"), new(
                "Links bovenaan staat waarover de kaart gaat.",
                "The top left says what the card is about."))
            { PointsAt = ".cn-card-title" },
            new("extra", new("Naast de titel", "Beside the title"), new(
                "Vlak naast de titel is plaats voor iets kleins, zoals een label met de status.",
                "Right beside the title there is room for something small, such as a badge with the status."))
            { PointsAt = ".cn-card-title + .cn-badge" },
            new("hint", new("Korte opmerking", "Short remark"), new(
                "Rechts in de kop kan een korte opmerking in het grijs staan.",
                "The right of the header can hold a short remark in grey."))
            { PointsAt = ".cn-card-hint" },
            new("actions", new("Knoppen", "Buttons"), new(
                "Wat je met de kaart kunt doen, staat helemaal rechts in de kop.",
                "What you can do with the card sits at the far right of the header."))
            { PointsAt = ".cn-card-header .cn-btn" },
            new("content", new("Inhoud", "Content"), new(
                "Er past alles in: tekst, cijfers, velden of een lijst. De delen staan onder elkaar, met overal evenveel ruimte ertussen.",
                "It holds anything: text, figures, fields or a list. The parts stand below each other, with the same space everywhere between them."))
            { PointsAt = ".example-invoice .cn-card-content" },
            new("plain", new("Zonder kop", "Without a header"), new(
                "Heeft een kaart geen titel, dan begint ze meteen met de inhoud.",
                "When a card has no title, it starts with its content right away."))
            { PointsAt = ".example-plain" },
            new("width", new("Breedte", "Width"), new(
                "Een kaart is zo breed als de plaats die het scherm haar geeft.",
                "A card is as wide as the room the screen gives it."))
            { PointsAt = ".cn-card" },
        ],
    };
}
