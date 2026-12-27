using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

/// <summary>Not a control: the drag helpers of the library, on markup that an application writes itself.</summary>
public partial class ReorderExample
{
    private const string FirstRow = "tbody tr:first-child";

    public static GalleryEntry Entry { get; } = new()
    {
        Id = "reorder",
        Example = typeof(ReorderExample),
        Title = new("Volgorde slepen", "Drag to reorder"),
        Purpose = new(
            "Zelf de volgorde bepalen door een rij te verslepen, zoals bij de lijnen van een document.",
            "Deciding the order yourself by dragging a row, as with the lines of a document."),
        Features =
        [
            new("grab", new("Vastnemen", "Picking up"), new(
                "Neem een rij vast bij de puntjes. Ze komt los uit de lijst en volgt je muis.",
                "Take hold of a row by its dots. It comes loose from the list and follows your mouse."))
            { PointsAt = $"{FirstRow} .cn-drag-handle" },
            new("room", new("Plaats maken", "Making room"), new(
                "Waar de rij terechtkomt, staat een leeg vak met een stippellijn. De andere rijen schuiven vloeiend opzij.",
                "Where the row will land there is an empty box with a dashed line. The other rows slide aside smoothly."))
            { PointsAt = "tbody" },
            new("drop", new("Loslaten", "Letting go"), new(
                "Laat los en de rij staat op haar nieuwe plaats. Pas dan krijgt de app de nieuwe volgorde, om ze te bewaren.",
                "Let go and the row is in its new place. Only then does the application get the new order, to save it."))
            { PointsAt = "tbody" },
            new("handle", new("Alleen aan de puntjes", "Only by the dots"), new(
                "Op de rest van de rij kun je gewoon klikken of tekst selecteren. Een app kan de puntjes verbergen tot je met de muis over de rij gaat.",
                "On the rest of the row you can click or select text as usual. An application can hide the dots until you move the mouse over the row."))
            { PointsAt = $"{FirstRow} td:not(:first-child)" },
            new("mouse", new("Alleen met de muis", "Only with the mouse"), new(
                "Met het toetsenbord kun je niet slepen. Met een vinger lukt het alleen als de app de puntjes daarvoor instelt.",
                "You cannot drag with the keyboard. With a finger it only works when the application sets up the dots for it."))
            { PointsAt = $"{FirstRow} .cn-drag-handle" },
            new("board", new("Naar een andere kolom", "To another column"), new(
                "Op een bord sleep je een kaart ook van de ene kolom naar de andere. Je kunt ze overal vastnemen, behalve op een knop, een link of een veld.",
                "On a board you can also drag a card from one column to another. You can take hold of it anywhere, except on a button, a link or a field."))
            { Variant = "board", PointsAt = ".cn-board-col:first-child .cn-board-card:first-child" },
            new("older", new("Oudere lijsten", "Older lists"), new(
                "Sommige lijsten slepen nog op de oude manier. De rij blijft dan bleek staan, en een gekleurde lijn toont boven welke rij ze terechtkomt.",
                "Some lists still drag the old way. The row then stays in place, pale, and a coloured line shows above which row it will land."))
            { Variant = "older", PointsAt = ".cn-line-dragging" },
        ],
    };

    private static readonly string[] Columns = ["Te doen", "Bezig", "Klaar"];

    private readonly CnDragReorder<Line> _drag = new();
    private readonly List<Card> _cards = [new("Kabels bestellen", "Te doen"), new("Lokaal opmeten", "Te doen"), new("Rekken plaatsen", "Bezig"), new("Offerte nakijken", "Klaar")];
    private List<Line> _lines = [new("Voorbereiding", 340), new("Kabel", 186), new("Montage", 1360), new("Opkuis", 170)];
    private ElementReference _list;
    private ElementReference _board;
    private CnSortable? _sortable;
    private string? _attached;

    [Parameter] public string? Variant { get; set; }

    protected override void OnParametersSet()
    {
        // The older helper shows what a drag looks like only while it lasts, so this variant starts in the middle of one.
        if (Variant == "older" && _attached != Variant)
        {
            _drag.StartDrag(3);
            _drag.DragOver(1);
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender && _attached == Variant)
        {
            return;
        }

        _attached = Variant;
        await DisposeAsync();
        _sortable = Variant switch
        {
            "board" => await CnSortable.AttachBoardAsync(JavaScript, _board, DropAsync, ".cn-board-col-body"),
            "older" => null,
            _ => await CnSortable.AttachAsync(JavaScript, _list, MoveAsync),
        };
    }

    public async ValueTask DisposeAsync()
    {
        if (_sortable is not null)
        {
            await _sortable.DisposeAsync();
            _sortable = null;
        }

        GC.SuppressFinalize(this);
    }

    private Task MoveAsync(int from, int to)
    {
        _lines = CnSortable.Move(_lines, from, to);
        StateHasChanged();
        return Task.CompletedTask;
    }

    private Task DropAsync(string name, string column, string? after)
    {
        _cards.RemoveAll(card => card.Name == name);
        _cards.Insert(_cards.FindIndex(card => card.Name == after) + 1, new Card(name, column));
        StateHasChanged();
        return Task.CompletedTask;
    }

    private sealed record Line(string Description, decimal Amount);

    private sealed record Card(string Name, string Column);
}
