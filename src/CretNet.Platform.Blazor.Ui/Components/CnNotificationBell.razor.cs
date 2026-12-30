using CretNet.Platform.Blazor.Ui.Notifications;
using Microsoft.AspNetCore.Components;

namespace CretNet.Platform.Blazor.Ui.Components;

public partial class CnNotificationBell : IDisposable
{
    [Inject] public CnNotificationState State { get; set; } = default!;

    /// <summary>Raised when a row with an action path is opened; the host
    /// navigates.</summary>
    [Parameter] public EventCallback<CnNotificationItem> OnOpen { get; set; }

    /// <summary>How often the badge re-asks for the counts. Zero disables
    /// polling — for a host that pushes instead.</summary>
    [Parameter] public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Role of the bell icon; null keeps the Action default. A shell that
    /// shows its top-bar icons as entities passes <see cref="CnIconRole.Entity"/>.</summary>
    [Parameter] public CnIconRole? IconRole { get; set; }

    /// <summary>The icon of what a notification is about, the same as that thing has elsewhere in the application. Without
    /// it, or when it gives null, the icon says how serious the notification is.</summary>
    [Parameter] public Func<CnNotificationItem, CnIconKind?>? IconFor { get; set; }

    // Resource-backed chrome strings, with host overrides; passed straight
    // through to the panel so a host localises in one place.
    #pragma warning disable BL0007 // Pure resource fallback stays culture-aware; explicit parameter values remain unchanged.
    /// <summary>The tooltip of the bell and the title of the inbox. Defaults to "Notifications".</summary>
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

    /// <summary>The text of an empty list, given the filter that is on.</summary>
    [Parameter] public Func<CnNotificationFilter, string> EmptyLabel { get; set; } = filter => filter switch
    {
        CnNotificationFilter.Archived => CnLabels.NothingArchived,
        CnNotificationFilter.ActionRequired => CnLabels.NoOpenActions,
        _ => CnLabels.YouAreAllCaughtUp,
    };

    /// <summary>How the moment of a notification is written. By default that is how long ago it was.</summary>
    [Parameter] public Func<DateTimeOffset, string> FormatWhen { get; set; } = occurredAt =>
    {
        var elapsed = DateTimeOffset.UtcNow - occurredAt;
        if (elapsed < TimeSpan.FromMinutes(1)) return CnLabels.JustNow;
        if (elapsed < TimeSpan.FromHours(1)) return CnLabels.Format(CnLabels.MinutesAgo, (int)elapsed.TotalMinutes);
        if (elapsed < TimeSpan.FromDays(1)) return CnLabels.Format(CnLabels.HoursAgo, (int)elapsed.TotalHours);
        var days = (int)elapsed.TotalDays;
        return days == 1 ? CnLabels.Yesterday : CnLabels.Format(CnLabels.DaysAgo, days);
    };

    private bool _open;
    private PeriodicTimer? _timer;
    private CancellationTokenSource? _polling;

    protected override void OnInitialized()
    {
        State.Changed += OnChanged;

        if (PollInterval <= TimeSpan.Zero)
            return;

        _polling = new CancellationTokenSource();
        _timer = new PeriodicTimer(PollInterval);
        _ = PollAsync(_polling.Token);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            await SafeRefreshAsync();
    }

    private async Task PollAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (_timer is not null && await _timer.WaitForNextTickAsync(cancellationToken))
                await SafeRefreshAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
        }
    }

    /// <summary>A shell must not start nagging about connectivity: a failed
    /// count catches up on the next tick.</summary>
    private async Task SafeRefreshAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await State.RefreshSummaryAsync(cancellationToken);
        }
        catch
        {
        }
    }

    private async Task ToggleAsync()
    {
        _open = !_open;
        if (_open)
            await State.RefreshAsync(CnNotificationFilter.All);
    }

    private void Close() => _open = false;

    private async Task OpenAsync(CnNotificationItem item)
    {
        _open = false;
        if (OnOpen.HasDelegate)
            await OnOpen.InvokeAsync(item);
    }

    private void OnChanged() => _ = InvokeAsync(StateHasChanged);

    public void Dispose()
    {
        State.Changed -= OnChanged;
        _polling?.Cancel();
        _polling?.Dispose();
        _timer?.Dispose();
    }
}
