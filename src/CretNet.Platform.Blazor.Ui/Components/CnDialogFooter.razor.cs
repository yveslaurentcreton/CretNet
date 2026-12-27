using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Components;

/// <summary>
/// The footer of a create/edit dialog: cancel, save, and — when the opener
/// wires it — save and open.
/// </summary>
/// <remarks>
/// <para>
/// "Save &amp; open" is not a second dialog and not a setting: it is a
/// callback the opener either provides or does not. A dialog for something
/// with a page of its own gets the third button; a dialog for something
/// without one never shows it, and the dialog content does not know the
/// difference.
/// </para>
/// <para>
/// Labels default to CretNet resources and may be overridden by the
/// consuming application. They go through <see cref="CnButton"/>'s busy
/// convention, so <c>{0:Saving|Save}</c> works here as anywhere.
/// </para>
/// </remarks>
public partial class CnDialogFooter
{
    /// <summary>Runs on a click on the save button. The footer does not close the dialog; the
    /// content does that when it is done.</summary>
    [Parameter, EditorRequired] public EventCallback OnSave { get; set; }
    /// <summary>Runs on a click on the cancel button, usually to close the dialog without a result.</summary>
    [Parameter, EditorRequired] public EventCallback OnCancel { get; set; }

    /// <summary>Absent, the middle button is not rendered at all.</summary>
    [Parameter] public EventCallback OnSaveAndOpen { get; set; }

    /// <summary>
    /// Hides the middle button while the callback stays wired — for a dialog
    /// that creates and edits with the same markup and only offers "open"
    /// on create.
    /// </summary>
    [Parameter] public bool ShowSaveAndOpen { get; set; } = true;

    /// <summary>While false both save buttons are off, for example as long as a required field is
    /// empty. Cancel keeps working.</summary>
    [Parameter] public bool CanSave { get; set; } = true;
    /// <summary>While true all buttons are off, so nothing is saved twice.</summary>
    [Parameter] public bool Saving { get; set; }

    #pragma warning disable BL0007 // Pure resource fallback stays culture-aware; explicit parameter values remain unchanged.
    /// <summary>The text of the save button. Defaults to "Save"; <c>{0:Saving|Save}</c> shows
    /// another text while saving.</summary>
    [Parameter] public string SaveLabel { get => field ?? CnLabels.Save; set; } = null!;
    /// <summary>The text of the middle button. Defaults to "Save &amp; open".</summary>
    [Parameter] public string SaveAndOpenLabel { get => field ?? CnLabels.SaveOpen; set; } = null!;
    /// <summary>The text of the cancel button. Defaults to "Cancel".</summary>
    [Parameter] public string CancelLabel { get => field ?? CnLabels.Cancel; set; } = null!;
    #pragma warning restore BL0007
    /// <summary>Extra CSS classes on the footer.</summary>
    [Parameter] public string? Class { get; set; }
}
