using System.Globalization;
using CretNet.Platform.Blazor.Ui.Notifications;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

/// <summary>An inbox in memory, in the place of a host's server. It has no effect outside the sample.</summary>
public sealed class SampleNotifications : ICnNotificationClient
{
    private const int PageSize = 5;

    private List<CnNotificationItem> _items = Start();

    private bool _failNext;

    /// <summary>The moment the sample counts from, so "3 hours ago" stays the same.</summary>
    public static DateTimeOffset Now { get; } = new(2026, 9, 24, 10, 0, 0, TimeSpan.Zero);

    /// <summary>Brings back the messages as they were, for a new example.</summary>
    public void StartAgain() => _items = Start();

    private static List<CnNotificationItem> Start() =>
    [
        Item(1, "Bank", CnNotificationSeverity.Error, "Betaling niet gekoppeld", "Fabrikam betaalde € 484,00 zonder mededeling.",
            Now.AddMinutes(-40), requiresAction: true),
        Item(2, "Verkoop", CnNotificationSeverity.Success, "Offerte aanvaard", "Northwind Traders aanvaardde offerte 2026-014.", Now.AddHours(-3)),
        Item(3, "Aankoop", CnNotificationSeverity.Information, "Levering onderweg", "Adventure Works levert op 28/09/2026.", Now.AddHours(-5)),
        Item(4, "Verkoop", CnNotificationSeverity.Warning, "Contract loopt af", "Het onderhoud bij Contoso stopt op 30/09/2026.",
            Now.AddHours(-26), requiresAction: true, isRead: true),
        Item(5, "Systeem", CnNotificationSeverity.Success, "Back-up gelukt", "Alle bestanden zijn bewaard.", Now.AddDays(-2), isRead: true),
        Item(6, "Bank", CnNotificationSeverity.Success, "Betaling ontvangen", "Adventure Works betaalde factuur 2026-009.", Now.AddDays(-6), isRead: true),
        Item(7, "Systeem", CnNotificationSeverity.Information, "Nieuwe versie", "De app is bijgewerkt.", Now.AddDays(-9), isRead: true),
    ];

    /// <summary>Makes the next page fail once, for showing what the inbox does then.</summary>
    public void FailNext() => _failNext = true;

    public Task<CnNotificationPage> GetPageAsync(CnNotificationFilter filter, string? cursor, int take, CancellationToken cancellationToken)
    {
        if (_failNext)
        {
            _failNext = false;
            throw new HttpRequestException("De server antwoordt niet.");
        }

        var older = _items.Where(item => Matches(item, filter) && (cursor is null || item.OccurredAt < Moment(cursor))).ToList();
        var page = older.Take(Math.Min(take, PageSize)).ToList();
        return Task.FromResult(new CnNotificationPage(page, page.Count < older.Count ? Cursor(page[^1]) : null));
    }

    public Task<CnNotificationSummary> GetSummaryAsync(CancellationToken cancellationToken) =>
        Task.FromResult(new CnNotificationSummary(
            _items.Count(item => Matches(item, CnNotificationFilter.Unread)),
            _items.Count(item => Matches(item, CnNotificationFilter.ActionRequired)),
            Now));

    public Task SetReadAsync(Guid id, bool read, CancellationToken cancellationToken) =>
        Change(item => item.Id == id, item => item with { ReadAt = read ? Now : null });

    public Task ArchiveAsync(Guid id, CancellationToken cancellationToken) =>
        Change(item => item.Id == id, item => item with { ArchivedAt = Now });

    public Task MarkAllReadAsync(CancellationToken cancellationToken) =>
        Change(item => Matches(item, CnNotificationFilter.Unread), item => item with { ReadAt = Now });

    private static bool Matches(CnNotificationItem item, CnNotificationFilter filter) => filter switch
    {
        CnNotificationFilter.Archived => item.ArchivedAt is not null,
        CnNotificationFilter.Unread => item.ArchivedAt is null && item.ReadAt is null,
        CnNotificationFilter.ActionRequired => item.ArchivedAt is null && item.RequiresAction,
        _ => item.ArchivedAt is null,
    };

    private static string Cursor(CnNotificationItem last) => last.OccurredAt.ToString("O", CultureInfo.InvariantCulture);

    private static DateTimeOffset Moment(string cursor) => DateTimeOffset.ParseExact(cursor, "O", CultureInfo.InvariantCulture);

    private Task Change(Func<CnNotificationItem, bool> which, Func<CnNotificationItem, CnNotificationItem> change)
    {
        for (var index = 0; index < _items.Count; index++)
        {
            if (which(_items[index]))
            {
                _items[index] = change(_items[index]);
            }
        }

        return Task.CompletedTask;
    }

    private static CnNotificationItem Item(
        int number,
        string category,
        CnNotificationSeverity severity,
        string title,
        string message,
        DateTimeOffset occurredAt,
        bool requiresAction = false,
        bool isRead = false) =>
        new(new Guid(number, 0, 0, [0, 0, 0, 0, 0, 0, 0, 0]), category, severity, "sample", title, message,
            $"#{category.ToLowerInvariant()}", null, null, requiresAction, occurredAt, isRead ? occurredAt : null, null);
}
