using CretNet.Platform.Blazor.Ui.Notifications;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Components;

public partial class CnNotificationCenter : IDisposable
{
    [Inject] public CnNotificationState State { get; set; } = default!;

    /// <summary>Raised when a row with an action path is opened. The host
    /// navigates — the component does not know what a route is.</summary>
    [Parameter] public EventCallback<CnNotificationItem> OnOpen { get; set; }

    /// <summary>Runs on a click on the cross. The inbox does not hide itself; whatever holds it does.</summary>
    [Parameter] public EventCallback OnClose { get; set; }

    /// <summary>The icon of what a notification is about, the same as that thing has elsewhere in the application. Without
    /// it, or when it gives null, the icon says how serious the notification is.</summary>
    [Parameter] public Func<CnNotificationItem, CnIconKind?>? IconFor { get; set; }

    // Resource-backed defaults; hosts may override wording with their own resources.
    #pragma warning disable BL0007 // Pure resource fallback stays culture-aware; explicit parameter values remain unchanged.
    /// <summary>The title of the inbox. Defaults to "Notifications".</summary>
    [Parameter] public string Title { get => field ?? CnLabels.Notifications; set; } = null!;
    /// <summary>The text of the link that marks everything as read. Defaults to "Mark all read".</summary>
    [Parameter] public string MarkAllReadLabel { get => field ?? CnLabels.MarkAllRead; set; } = null!;
    /// <summary>The tooltip of the cross that closes the inbox. Defaults to "Close".</summary>
    [Parameter] public string CloseLabel { get => field ?? CnLabels.Close; set; } = null!;
    /// <summary>The filter that shows everything except the archive. Defaults to "All".</summary>
    [Parameter] public string AllLabel { get => field ?? CnLabels.All; set; } = null!;
    /// <summary>The filter that shows what has not been read. Defaults to "Unread".</summary>
    [Parameter] public string UnreadLabel { get => field ?? CnLabels.Unread; set; } = null!;
    /// <summary>The filter that shows what still expects something from the reader. Defaults to "Action".</summary>
    [Parameter] public string ActionLabel { get => field ?? CnLabels.Action; set; } = null!;
    /// <summary>The filter that shows the archive. Defaults to "Archive".</summary>
    [Parameter] public string ArchivedLabel { get => field ?? CnLabels.Archive; set; } = null!;
    /// <summary>The heading above the unread notifications. Defaults to "New".</summary>
    [Parameter] public string NewGroupLabel { get => field ?? CnLabels.New; set; } = null!;
    /// <summary>The heading above the notifications that have been read. Defaults to "Earlier".</summary>
    [Parameter] public string EarlierGroupLabel { get => field ?? CnLabels.Earlier; set; } = null!;
    /// <summary>The button below the list that loads older notifications. Defaults to "Older notifications".</summary>
    [Parameter] public string OlderLabel { get => field ?? CnLabels.OlderNotifications; set; } = null!;
    /// <summary>What shows while notifications are loading. Defaults to "…".</summary>
    [Parameter] public string LoadingLabel { get => field ?? CnLabels.Ellipsis; set; } = null!;
    /// <summary>The heading when loading failed. Defaults to "Could not load notifications".</summary>
    [Parameter] public string FailedLabel { get => field ?? CnLabels.CouldNotLoadNotifications; set; } = null!;
    /// <summary>The button that loads again after a failure. Defaults to "Try again".</summary>
    [Parameter] public string RetryLabel { get => field ?? CnLabels.TryAgain; set; } = null!;
    /// <summary>The label on a notification that expects something from the reader. Defaults to "Action needed".</summary>
    [Parameter] public string ActionNeededLabel { get => field ?? CnLabels.ActionNeeded; set; } = null!;
    /// <summary>The tooltip of the button that archives a notification. Defaults to "Archive".</summary>
    [Parameter] public string ArchiveLabel { get => field ?? CnLabels.Archive; set; } = null!;
    /// <summary>The tooltip of the dot on an unread notification. Defaults to "Mark read".</summary>
    [Parameter] public string MarkReadLabel { get => field ?? CnLabels.MarkRead; set; } = null!;
    /// <summary>The tooltip of the dot on a notification that has been read. Defaults to "Mark unread".</summary>
    [Parameter] public string MarkUnreadLabel { get => field ?? CnLabels.MarkUnread; set; } = null!;
    #pragma warning restore BL0007

    /// <summary>Empty-state line per filter — "nothing archived" and "all
    /// caught up" are different kinds of empty.</summary>
    [Parameter] public Func<CnNotificationFilter, string> EmptyLabel { get; set; } = filter => filter switch
    {
        CnNotificationFilter.Archived => CnLabels.NothingArchived,
        CnNotificationFilter.ActionRequired => CnLabels.NoOpenActions,
        _ => CnLabels.YouAreAllCaughtUp,
    };

    /// <summary>How a moment is written. Default is a relative phrase: an
    /// inbox answers "how long has this been sitting here", not "what time
    /// was it".</summary>
    [Parameter] public Func<DateTimeOffset, string> FormatWhen { get; set; } = occurredAt =>
    {
        var elapsed = DateTimeOffset.UtcNow - occurredAt;
        if (elapsed < TimeSpan.FromMinutes(1)) return CnLabels.JustNow;
        if (elapsed < TimeSpan.FromHours(1)) return CnLabels.Format(CnLabels.MinutesAgo, (int)elapsed.TotalMinutes);
        if (elapsed < TimeSpan.FromDays(1)) return CnLabels.Format(CnLabels.HoursAgo, (int)elapsed.TotalHours);
        var days = (int)elapsed.TotalDays;
        return days == 1 ? CnLabels.Yesterday : CnLabels.Format(CnLabels.DaysAgo, days);
    };

    protected override async Task OnInitializedAsync()
    {
        State.Changed += OnChanged;
        await State.RefreshAsync(CnNotificationFilter.All);
    }

    private void OnChanged() => _ = InvokeAsync(StateHasChanged);

    private List<CnNotificationItem> Unread => State.Items.Where(item => item.ReadAt is null).ToList();
    private List<CnNotificationItem> Earlier => State.Items.Where(item => item.ReadAt is not null).ToList();

    private IReadOnlyList<(CnNotificationFilter Filter, string Label, int Count)> Tabs =>
    [
        (CnNotificationFilter.All, AllLabel, 0),
        (CnNotificationFilter.Unread, UnreadLabel, State.UnreadCount),
        (CnNotificationFilter.ActionRequired, ActionLabel, State.ActionRequiredCount),
        (CnNotificationFilter.Archived, ArchivedLabel, 0),
    ];

    private async Task OpenAsync(CnNotificationItem item)
    {
        if (item.ReadAt is null)
            await State.SetReadAsync(item, true);

        if (item.ActionPath is not null && OnOpen.HasDelegate)
            await OnOpen.InvokeAsync(item);
    }

    private static string Tone(CnNotificationSeverity severity) => severity switch
    {
        CnNotificationSeverity.Success => "success",
        CnNotificationSeverity.Warning => "warning",
        CnNotificationSeverity.Error => "error",
        _ => "info",
    };

    private static CnIconKind Icon(CnNotificationSeverity severity) => severity switch
    {
        CnNotificationSeverity.Success => CnIconKind.CheckCircle,
        CnNotificationSeverity.Warning => CnIconKind.Warning,
        CnNotificationSeverity.Error => CnIconKind.ErrorCircle,
        _ => CnIconKind.InfoCircle,
    };

    public void Dispose() => State.Changed -= OnChanged;
}
