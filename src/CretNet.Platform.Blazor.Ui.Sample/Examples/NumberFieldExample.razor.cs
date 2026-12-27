using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class NumberFieldExample
{
    private const string Amount = ".example-amount input";
    private const string Discount = ".example-discount input";
    private const string Term = ".example-term input";
    private const string AmountWithEcho = ".example-amount input, .example-echo";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnnumberfield",
        Controls = [typeof(CnNumberField), typeof(CnCurrencyField), typeof(CnPercentField)],
        Example = typeof(NumberFieldExample),
        Title = new("Getal, bedrag en percentage", "Number, amount and percentage"),
        Purpose = new(
            "Drie velden voor cijfers. Je typt zoals je gewend bent, het veld leest het en schrijft het netjes terug.",
            "Three fields for figures. You type the way you are used to, the field reads it and writes it back neatly."),
        Features =
        [
            new("kinds", new("Drie soorten", "Three kinds"), new(
                "Een getal, een bedrag met de munt ervoor, en een percentage met % erachter. Op een telefoon krijg je het klavier met cijfers.",
                "A number, an amount with its currency in front, and a percentage with % behind it. On a phone you get the keypad with figures."))
            { PointsAt = ".example-count input, .example-amount input, .example-discount input" },
            new("separators", new("Komma of punt", "Comma or point"), new(
                "12,5 en 12.5 zijn hetzelfde. Staan ze er allebei in, dan is de laatste het decimaalteken: ook 1,234.50 wordt 1.234,50.",
                "12,5 and 12.5 are the same. When both are there, the last one is the decimal separator: 1,234.50 becomes 1.234,50 as well."))
            { Steps = [GalleryStep.Choose(Amount, "1,234.50")], PointsAt = Amount },
            new("thousands", new("Punt voor duizend", "Point for thousands"), new(
                "In een getal en een bedrag staat een punt met precies drie cijfers erachter voor duizend: 1.500 is vijftienhonderd. Met een komma is het anderhalf.",
                "In a number and an amount, a point with exactly three digits after it stands for thousands: 1.500 is fifteen hundred. With a comma it is one and a half."))
            { Steps = [GalleryStep.Choose(Amount, "1.500")], PointsAt = AmountWithEcho },
            new("percent", new("Punt in een percentage", "Point in a percentage"), new(
                "In een percentage is ook een punt met drie cijfers erachter het decimaalteken: 1.500 is hier anderhalf. Het %-teken mag je mee typen.",
                "In a percentage a point with three digits after it is the decimal separator too: 1.500 is one and a half here. You may type the % sign as well."))
            { Steps = [GalleryStep.Choose(Discount, "1.500 %")], PointsAt = Discount },
            new("tidy", new("Netjes geschreven", "Tidy notation"), new(
                "Zodra je op Enter drukt of het veld verlaat, wordt 1234,5 netjes 1.234,50. Tijdens het typen verandert er niets.",
                "As soon as you press Enter or leave the field, 1234,5 becomes 1.234,50. Nothing changes while you type."))
            { Steps = [GalleryStep.Choose(Amount, "1234,5")], PointsAt = Amount },
            new("paste", new("Plakken", "Pasting"), new(
                "Spaties en de tekens €, $ en £ vallen weg. Een bedrag uit een mail, zoals € 1 234,50, plak je dus zo in het veld.",
                "Spaces and the signs €, $ and £ drop out. So an amount from a mail, such as € 1 234,50, can be pasted straight into the field."))
            { Steps = [GalleryStep.Choose(Amount, "€ 1 234,50")], PointsAt = Amount },
            new("unreadable", new("Geen getal", "Not a number"), new(
                "Wat geen getal is, telt als leeg. Typ dus de eenheid niet mee: 30 is goed, 30 dagen niet.",
                "What is not a number counts as empty. So do not type the unit: 30 is fine, 30 days is not."))
            { Steps = [GalleryStep.Choose(Term, "30 dagen")], PointsAt = Term },
            new("empty", new("Leeg is niet nul", "Empty is not zero"), new(
                "Maak je het veld leeg, dan is er niets ingevuld. Typ je 0, dan is het nul. Het scherm kent het verschil.",
                "Clear the field and nothing is filled in. Type 0 and it is zero. The screen knows the difference."))
            { Steps = [GalleryStep.Choose(Amount, "")], PointsAt = AmountWithEcho },
            new("limits", new("Minimum en maximum", "Minimum and maximum"), new(
                "Een gewoon getal kan grenzen hebben: typ je hier 120, dan wordt het 90. Een bedrag en een percentage hebben er geen en mogen negatief zijn.",
                "A plain number can have limits: type 120 here and it becomes 90. An amount and a percentage have none and may be negative."))
            { Steps = [GalleryStep.Choose(Term, "120")], PointsAt = Term },
            new("decimals", new("Decimalen", "Decimals"), new(
                "Standaard toont een bedrag twee decimalen, en een getal of percentage hoogstens twee. Van 99,995 zie je dan 100,00, maar het scherm krijgt alle cijfers.",
                "By default an amount shows two decimals, and a number or percentage at most two. Of 99,995 you then see 100,00, but the screen gets every digit."))
            { Steps = [GalleryStep.Choose(Amount, "99,995")], PointsAt = AmountWithEcho },
            new("unit", new("Eenheid in het veld", "Unit in the field"), new(
                "Achteraan in een getal of een bedrag kan een eenheid staan, zoals dagen of /u. De cijfers blijven er altijd naast staan.",
                "A unit can sit at the end of a number or an amount, such as days or /h. The figures always stay clear of it."))
            { PointsAt = ".cn-money-unit" },
            new("currency", new("Andere munt", "Another currency"), new(
                "Het teken volgt de munt: €, $ of £. Een andere munt toont haar code, zoals CHF. Er wordt niets omgerekend.",
                "The sign follows the currency: €, $ or £. Another currency shows its code, such as CHF. Nothing is converted."))
            { PointsAt = ".example-currency .cn-money-sign" },
            new("compact", new("Compact", "Compact"), new(
                "Het label staat vóór het veld en het veld is lager, voor een kopregel of een lijn van een document.",
                "The label sits before the field and the field is lower, for a header row or a line of a document."))
            { PointsAt = ".cn-field--compact" },
            new("locked", new("Alleen lezen", "Read-only"), new(
                "Een veld dat je niet kan invullen is grijs. Uit een veld dat je alleen kan lezen, kopieer je het bedrag nog wel.",
                "A field you cannot fill in is grey. From a read-only field you can still copy the amount."))
            { PointsAt = ".cn-input[readonly], .cn-input[disabled]" },
        ],
    };

    private decimal? _count = 12.5m;
    private decimal? _amount = 1250.5m;
    private decimal? _discount = 7.5m;
    private decimal? _term = 30;
    private decimal? _rate = 85;
    private decimal? _dollars = 640;
    private decimal? _francs = 575;
}
