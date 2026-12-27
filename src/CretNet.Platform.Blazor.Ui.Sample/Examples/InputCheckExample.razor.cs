using System.ComponentModel.DataAnnotations;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components.Forms;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

public partial class InputCheckExample
{
    private const string ExistingName = "Contoso";
    private const string Name = ".example-name input";
    private const string Limit = ".example-limit input";
    private const string SaveButton = ".example-save";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "input-check",
        Example = typeof(InputCheckExample),
        Title = new("Controle op invoer", "Checking input"),
        Purpose = new(
            "Hoe een veld in een formulier laat zien dat er iets ontbreekt of niet klopt.",
            "How a field in a form shows that something is missing or wrong."),
        Features =
        [
            new("start", new("Eerst geen rood", "No red at first"), new(
                "Een nieuw formulier begint zonder meldingen. Ze komen pas als je bewaart of een veld verandert.",
                "A new form starts without messages. They only come when you save or change a field."))
            { PointsAt = $"{Name}, {Limit}" },
            new("missing", new("Iets vergeten", "Something missing"), new(
                "Bij het bewaren krijgt elk veld dat niet klopt een rode rand. Eronder staat wat er scheelt, met één regel per fout.",
                "When you save, every field that is not right gets a red border. Below it you read what is wrong, one line for each error."))
            { Steps = [GalleryStep.Click(SaveButton)], PointsAt = ".cn-field-error" },
            new("corrected", new("Verbeteren", "Correcting"), new(
                "Vul je de naam in, dan is het rood bij dat veld weg vanaf de eerste letter. Een bedrag telt pas als je het veld verlaat.",
                "Fill in the name and the red at that field is gone from the first letter. An amount only counts when you leave the field."))
            { Steps = [GalleryStep.Click(SaveButton), GalleryStep.Type(Name, "Fabrikam")], PointsAt = Name },
            new("wrong", new("Verkeerde waarde", "Wrong value"), new(
                "Je hoeft niet te bewaren om een fout te zien. Een limiet van -250 geeft een melding zodra je het veld verlaat.",
                "You do not have to save to see an error. A limit of -250 gives a message as soon as you leave the field."))
            { Steps = [GalleryStep.Choose(Limit, "-250")], PointsAt = ".cn-field-error" },
            new("refused", new("Fout bij het bewaren", "Error while saving"), new(
                "Soms blijkt pas bij het bewaren dat iets niet kan, zoals een naam die al bestaat. Die melding komt op dezelfde plaats.",
                "Sometimes only saving shows that something is not possible, such as a name that already exists. That message comes in the same place."))
            { Steps = [GalleryStep.Type(Name, ExistingName), GalleryStep.Choose(Limit, "2500"), GalleryStep.Click(SaveButton)], PointsAt = ".cn-field-error" },
            new("saved", new("Alles in orde", "All in order"), new(
                "Klopt alles, dan wordt er bewaard en staat er nergens nog rood.",
                "When everything is right it is saved, and there is no red left."))
            { Steps = [GalleryStep.Type(Name, "Fabrikam"), GalleryStep.Choose(Limit, "2500"), GalleryStep.Click(SaveButton)], PointsAt = ".cn-badge" },
            new("fields", new("Welke velden", "Which fields"), new(
                "Zo werkt het voor tekst, cijfers, datum, uur, keuzelijst en opzoekveld. Een vinkje, een periode en datum met uur tonen zelf geen melding.",
                "It works like this for text, figures, date, time, choice list and lookup field. A checkbox, a period and date with time show no message themselves."))
            { PointsAt = ".example-name, .example-limit" },
        ],
    };

    private readonly Customer _customer = new();
    private readonly EditContext _form;
    private readonly ValidationMessageStore _refusals;
    private bool _saved;

    public InputCheckExample()
    {
        _form = new EditContext(_customer);
        _refusals = new ValidationMessageStore(_form);
        _form.OnFieldChanged += (_, change) =>
        {
            _saved = false;
            _refusals.Clear(change.FieldIdentifier);
        };
    }

    private void Save()
    {
        _saved = _customer.Name != ExistingName;
        if (!_saved)
        {
            _refusals.Add(() => _customer.Name!, "Er is al een klant met deze naam.");
            _form.NotifyValidationStateChanged();
        }
    }

    private sealed class Customer
    {
        [Required(ErrorMessage = "Vul een naam in.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Vul een kredietlimiet in.")]
        [Range(0d, 1_000_000d, ErrorMessage = "Een kredietlimiet is niet negatief en hoogstens een miljoen.")]
        public decimal? Limit { get; set; }
    }
}
