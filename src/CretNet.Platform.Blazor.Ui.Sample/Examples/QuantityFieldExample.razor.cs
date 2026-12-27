using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public enum SampleDurationUnit
{
    Minute,
    Hour,
    Day,
}

public partial class QuantityFieldExample
{
    private const string Quantity = ".example-duration input";
    private const string Unit = ".example-duration select";
    private const string Frame = ".example-duration .cn-quantity-frame";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "cnquantityfield",
        Controls = [typeof(CnQuantityField<>)],
        Example = typeof(QuantityFieldExample),
        Title = new("Hoeveelheid met eenheid", "Quantity with a unit"),
        Purpose = new(
            "Een getal en zijn eenheid in één veld, zoals 15 minuten of 3 stuks.",
            "A number and its unit in one field, such as 15 minutes or 3 pieces."),
        Features =
        [
            new("frame", new("Eén kader", "One frame"), new(
                "Het getal en de eenheid zitten samen in één kader. Met Tab ga je van het getal naar de eenheid.",
                "The number and the unit sit together in one frame. Tab takes you from the number to the unit."))
            { PointsAt = Frame },
            new("unit", new("Andere eenheid", "Another unit"), new(
                "Kies de eenheid uit de lijst. Het getal blijft staan en wordt niet omgerekend: 15 minuten wordt hier 15 uur.",
                "Choose the unit from the list. The number stays and is not converted: 15 minutes becomes 15 hours here."))
            { Steps = [GalleryStep.Choose(Unit, "1")], PointsAt = Frame },
            new("plural", new("Enkelvoud en meervoud", "Singular and plural"), new(
                "De eenheid kan het getal volgen: bij 15 staat er minuten, bij 1 minuut.",
                "The unit can follow the number: with 15 it says minutes, with 1 it says minute."))
            { Steps = [GalleryStep.Choose(Quantity, "1")], PointsAt = Frame },
            new("notation", new("Komma of punt", "Comma or point"), new(
                "Komma of punt maakt hier niet uit, ook niet met drie cijfers erachter: 1.250 wordt 1,25. Je ziet standaard hoogstens vier decimalen.",
                "Comma or point makes no difference here, not even with three digits after it: 1.250 becomes 1,25. By default you see at most four decimals."))
            { Steps = [GalleryStep.Choose(Quantity, "1.250")], PointsAt = Frame },
            new("empty", new("Leeg is niet nul", "Empty is not zero"), new(
                "Zonder getal is er niets ingevuld, ook als er een eenheid staat. Tekst die geen getal is, telt ook als leeg.",
                "Without a number nothing is filled in, even when there is a unit. Text that is not a number counts as empty too."))
            { Steps = [GalleryStep.Choose(Quantity, "")], PointsAt = Frame },
            new("limits", new("Minimum en maximum", "Minimum and maximum"), new(
                "Het getal kan grenzen hebben. Deze duur kan niet onder nul: typ je -3, dan wordt het 0 zodra je het veld verlaat.",
                "The number can have limits. This duration cannot go below zero: type -3 and it becomes 0 as soon as you leave the field."))
            { Steps = [GalleryStep.Choose(Quantity, "-3")], PointsAt = Frame },
            new("fixed", new("Vaste eenheid", "Fixed unit"), new(
                "Ligt de eenheid vast, dan verander je alleen het getal. Het pijltje van de lijst is dan weg.",
                "When the unit is fixed, you only change the number. The arrow of the list is then gone."))
            { PointsAt = ".example-fixed .cn-quantity-frame" },
            new("unset", new("Nog geen eenheid", "No unit yet"), new(
                "Zolang je geen eenheid kiest, blijft die plaats leeg. Na je keuze is de lege regel weg uit de lijst.",
                "As long as you choose no unit, its place stays empty. After your choice the empty line is gone from the list."))
            { PointsAt = ".example-unset .cn-quantity-frame" },
            new("former", new("Eenheid van vroeger", "Unit from the past"), new(
                "De eenheid dagen zit hier niet meer in de lijst, maar was al gekozen. Zo'n eenheid blijft staan tot je een andere kiest.",
                "The unit days is no longer in this list, but was already chosen. Such a unit stays until you choose another one."))
            { PointsAt = ".example-former .cn-quantity-frame" },
            new("compact", new("Compact", "Compact"), new(
                "Het label staat vóór het veld en het veld is lager, voor een kopregel of een lijn van een document.",
                "The label sits before the field and the field is lower, for a header row or a line of a document."))
            { PointsAt = ".cn-field--compact" },
            new("locked", new("Alleen lezen", "Read-only"), new(
                "Het kader is grijs en ook de eenheid ligt vast. Het getal kan je nog selecteren en kopiëren.",
                "The frame is grey and the unit is fixed as well. You can still select and copy the number."))
            { PointsAt = ".example-locked .cn-quantity-frame" },
        ],
    };

    private static readonly SampleDurationUnit[] Units = Enum.GetValues<SampleDurationUnit>();
    private static readonly SampleDurationUnit[] ShortUnits = [SampleDurationUnit.Minute, SampleDurationUnit.Hour];
    private static readonly SampleDurationUnit?[] OptionalUnits = [.. Units];

    private decimal? _duration = 15;
    private SampleDurationUnit _durationUnit = SampleDurationUnit.Minute;
    private decimal? _delivery = 1;
    private SampleDurationUnit _deliveryUnit = SampleDurationUnit.Day;
    private decimal? _work = 7.5m;
    private decimal? _wait;
    private SampleDurationUnit? _waitUnit;
    private decimal? _warranty = 60;
    private SampleDurationUnit _warrantyUnit = SampleDurationUnit.Day;

    private static string TextOf(SampleDurationUnit? unit, decimal? quantity) => TextOf(unit ?? SampleDurationUnit.Minute, quantity);

    private static string TextOf(SampleDurationUnit unit, decimal? quantity) => (unit, quantity == 1) switch
    {
        (SampleDurationUnit.Minute, true) => "minuut",
        (SampleDurationUnit.Minute, false) => "minuten",
        (SampleDurationUnit.Hour, _) => "uur",
        (SampleDurationUnit.Day, true) => "dag",
        _ => "dagen",
    };
}
