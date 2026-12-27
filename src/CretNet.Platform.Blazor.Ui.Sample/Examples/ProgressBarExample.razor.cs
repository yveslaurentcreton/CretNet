using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class ProgressBarExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnprogressbar",
        Controls = [typeof(CnProgressBar)],
        Example = typeof(ProgressBarExample),
        Title = new("Voortgang", "Progress"),
        Purpose = new(
            "Toont hoeveel er van een maximum op is, zoals uren van een budget, en hoeveel het erover gaat.",
            "Shows how much of a maximum is used, such as hours of a budget, and how far it goes over."),
        Features =
        [
            new("used", new("Wat op is", "What is used"), new(
                "Het gekleurde deel is wat er al op is. Verandert het cijfer, dan schuift de balk vloeiend mee.",
                "The coloured part is what has been used. When the figure changes, the bar slides along smoothly."))
            { PointsAt = ".example-design" },
            new("line", new("De streep is het maximum", "The line is the maximum"), new(
                "De streep staat niet aan het einde van de balk maar op 70 %. Zo blijft er plaats om te tonen wat erover gaat.",
                "The line is not at the end of the bar but at 70%. That leaves room to show what goes over."))
            { PointsAt = ".example-design" },
            new("over", new("Over het maximum", "Over the maximum"), new(
                "Wat voorbij de streep komt, is rood. Tot ongeveer 40 % te veel groeit het rood mee; daarna blijft de balk zoals hij is.",
                "What passes the line is red. Up to about 40% too much the red part grows; after that the bar stays as it is."))
            { Steps = [GalleryStep.Click(".example-book")], PointsAt = ".example-design" },
            new("empty", new("Lege balk", "Empty bar"), new(
                "Is er nog niets gebruikt, dan is de balk leeg. Hij is ook leeg als er geen maximum is.",
                "When nothing has been used yet, the bar is empty. It is also empty when there is no maximum."))
            { PointsAt = ".example-empty" },
            new("figures", new("De juiste cijfers", "The exact figures"), new(
                "De balk zelf toont geen cijfers. Ga er met de muis over en je leest ze, als de app ze meegeeft.",
                "The bar itself shows no figures. Move the mouse over it to read them, when the application supplies them."))
            { PointsAt = ".cn-bar[title]" },
            new("large", new("Dikke balk", "Thick bar"), new(
                "Dezelfde balk bestaat ook dikker, bijvoorbeeld voor een totaal.",
                "The same bar also comes thicker, for example for a total."))
            { PointsAt = ".cn-bar--lg" },
        ],
    };

    private int _hours = 36;
}
