using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class AvatarExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnavatar",
        Controls = [typeof(CnAvatar)],
        Example = typeof(AvatarExample),
        Title = new("Avatar", "Avatar"),
        Purpose = new(
            "Een rondje dat voor een persoon of een bedrijf staat, met een foto of met initialen.",
            "A circle that stands for a person or a company, with a photo or with initials."),
        Features =
        [
            new("initials", new("Initialen", "Initials"), new(
                "Zonder foto staan er twee letters: de eerste van het eerste en van het laatste woord. Een naam van één woord krijgt één letter.",
                "Without a photo there are two letters: the first of the first and of the last word. A name of one word gets one letter."))
            { PointsAt = ".example-names .cn-avatar:not(:last-child)" },
            new("photo", new("Foto", "Photo"), new(
                "Heeft de app een foto van de persoon of het bedrijf, dan staat die er rond uitgesneden. Bij een nieuwe foto veranderen alle avatars op het scherm mee.",
                "When the application has a photo of the person or the company, that shows, cut to a circle. With a new photo every avatar on the screen changes too."))
            { PointsAt = ".example-person .cn-avatar" },
            new("unknown", new("Geen naam", "No name"), new(
                "Is er geen naam, dan staat er een vraagteken.",
                "When there is no name, there is a question mark."))
            { PointsAt = ".example-names .cn-avatar:last-child" },
            new("size", new("Grootte", "Size"), new(
                "Een avatar kan elke grootte hebben. De letters groeien mee.",
                "An avatar can have any size. The letters grow with it."))
            { PointsAt = ".example-sizes .cn-avatar" },
            new("name", new("Volledige naam", "Full name"), new(
                "Ga er met de muis over en je leest de volledige naam. Een schermlezer slaat de avatar over.",
                "Move the mouse over it and you read the full name. A screen reader skips the avatar."))
            { PointsAt = ".example-person .cn-avatar" },
        ],
    };
}
