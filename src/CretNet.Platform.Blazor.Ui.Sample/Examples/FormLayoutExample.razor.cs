using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class FormLayoutExample
{
    public static GalleryEntry Entry { get; } = new()
    {
        Id = "form-layout",
        Example = typeof(FormLayoutExample),
        Title = new("Formulier", "Form layout"),
        Purpose = new(
            "Hoe velden naast en onder elkaar staan, op een pagina en in een dialoog. Het formulier past zich aan de breedte van het scherm aan.",
            "How fields stand beside and below each other, on a page and in a dialog. The form adapts to the width of the screen."),
        Features =
        [
            new("columns", new("Kolommen", "Columns"), new(
                "Vier velden naast elkaar, op een kleiner scherm twee en op een telefoon één. Op een heel breed scherm komen er kolommen bij, zodat een veld niet uitrekt.",
                "Four fields side by side, two on a smaller screen and one on a phone. On a very wide screen columns are added, so a field does not stretch."))
            { PointsAt = ".example-page" },
            new("wide", new("Volle breedte", "Full width"), new(
                "Een veld dat meer plaats vraagt, neemt de hele regel, zoals een opmerking.",
                "A field that needs more room takes the whole line, such as a comment."))
            { PointsAt = ".example-wide" },
            new("totals", new("Totalen", "Totals"), new(
                "De bedragen staan rechts op één regel, met het totaal in het vet.",
                "The amounts stand on one line on the right, with the total in bold."))
            { PointsAt = ".cn-totals-strip" },
            new("buttons", new("Knoppen", "Buttons"), new(
                "Rechts onder het formulier. Is er te weinig plaats, dan gaan ze verder op de volgende regel.",
                "On the right below the form. When there is not enough room they continue on the next line."))
            { PointsAt = ".cn-toolbar" },
            new("choice", new("Keuze vooraf", "Choice first"), new(
                "Voor twee of drie mogelijkheden die je allemaal wilt zien. De gekozen kant krijgt de accentkleur, en hier veranderen de velden eronder mee.",
                "For two or three options that you want to see all at once. The chosen side gets the accent colour, and here the fields below change with it."))
            { Steps = [GalleryStep.Click(".cn-seg button:nth-child(2)")], PointsAt = ".cn-seg" },
            new("pair", new("Twee op één regel", "Two on one line"), new(
                "Korte velden die samen horen, delen een regel. Dat blijft zo op een telefoon.",
                "Short fields that belong together share a line. That stays so on a phone."))
            { Steps = [GalleryStep.Click(".cn-seg button:nth-child(2)")], PointsAt = ".cn-form-row2" },
            new("lookup", new("Veld met een knop", "Field with a button"), new(
                "De knop staat naast het veld en het resultaat eronder: groen als het gelukt is, oker als je moet opletten en rood bij een fout.",
                "The button stands beside the field and the result below it: green when it worked, ochre when you should pay attention and red for an error."))
            { Steps = [GalleryStep.Click(".example-lookup")], PointsAt = ".cn-vat-row, .cn-vat-status" },
            new("stack", new("Onder elkaar", "Below each other"), new(
                "In een kleine dialoog staan velden in één kolom, hoe breed het scherm ook is.",
                "In a small dialog fields stand in one column, however wide the screen is."))
            { PointsAt = ".example-stack" },
            new("address", new("Adres", "Address"), new(
                "Straat en gemeente krijgen de ruimte. Nummer, bus en postcode blijven smal.",
                "Street and town get the room. Number, box and postal code stay narrow."))
            { PointsAt = ".cn-addr-line1, .cn-addr-line2" },
        ],
    };

    private bool _isPerson;
    private string? _number = "0123.456.789";
    private string? _company;

    private void LookUp() => _company = "Fabrikam";
}
