using CretNet.Platform.Blazor.Ui.Components;

namespace CretNet.Platform.Blazor.Ui.Sample;

/// <summary>One row of the sample list. The companies are the usual fictional ones.</summary>
public sealed record SampleInvoice
{
    public required Guid Id { get; init; }
    public required string Number { get; init; }
    public required string Customer { get; init; }
    public required DateOnly Date { get; init; }
    public required decimal Amount { get; init; }
    public required Demo.SampleStatus Status { get; init; }
}

/// <summary>An in-memory list that filters, searches, sorts and pages the way a host's server does.</summary>
public static class SampleInvoices
{
    private static readonly SampleInvoice[] All =
    [
        Invoice(12, "Contoso", new(2026, 9, 21), 1210.00m, Demo.SampleStatus.Draft),
        Invoice(11, "Fabrikam", new(2026, 9, 17), 484.00m, Demo.SampleStatus.Sent),
        Invoice(10, "Northwind Traders", new(2026, 9, 14), 2662.00m, Demo.SampleStatus.Sent),
        Invoice(9, "Adventure Works", new(2026, 9, 8), 151.25m, Demo.SampleStatus.Paid),
        Invoice(8, "Tailspin Toys", new(2026, 9, 2), 3025.00m, Demo.SampleStatus.Paid),
        Invoice(7, "Contoso", new(2026, 8, 28), 96.80m, Demo.SampleStatus.Cancelled),
        Invoice(6, "Fourth Coffee", new(2026, 8, 21), 726.00m, Demo.SampleStatus.Paid),
        Invoice(5, "Litware", new(2026, 8, 12), 1815.00m, Demo.SampleStatus.Paid),
        Invoice(4, "Wingtip Toys", new(2026, 7, 30), 242.00m, Demo.SampleStatus.Paid),
        Invoice(3, "Proseware", new(2026, 7, 9), 5445.00m, Demo.SampleStatus.Paid),
        Invoice(2, "Fabrikam", new(2026, 6, 25), 605.00m, Demo.SampleStatus.Paid),
        Invoice(1, "Northwind Traders", new(2026, 6, 4), 1331.00m, Demo.SampleStatus.Paid),
    ];

    /// <summary>What is still to be paid.</summary>
    public static decimal Open => All.Where(invoice => invoice.Status == Demo.SampleStatus.Sent).Sum(invoice => invoice.Amount);

    public static CnGridPage<SampleInvoice> Page(CnGridRequest request, Demo.SampleStatus? status = null)
    {
        var filtered = All.Where(invoice => status is null || invoice.Status == status);
        return CnGridPage.From(Sort(filtered, request), request, Matches);
    }

    public static IReadOnlyList<SampleInvoice> Find(string? search) =>
        [.. All.Where(invoice => string.IsNullOrWhiteSpace(search) || Matches(invoice, search)).Take(5)];

    private static IEnumerable<SampleInvoice> Sort(IEnumerable<SampleInvoice> invoices, CnGridRequest request)
    {
        Func<SampleInvoice, object> key = request.SortField switch
        {
            nameof(SampleInvoice.Customer) => invoice => invoice.Customer,
            nameof(SampleInvoice.Date) => invoice => invoice.Date,
            nameof(SampleInvoice.Amount) => invoice => invoice.Amount,
            _ => invoice => invoice.Number,
        };
        var newestFirst = request.SortField is null;
        return newestFirst || request.SortDescending ? invoices.OrderByDescending(key) : invoices.OrderBy(key);
    }

    private static bool Matches(SampleInvoice invoice, string search) =>
        CnGridPage.Matches(search, invoice.Number, invoice.Customer);

    private static SampleInvoice Invoice(int number, string customer, DateOnly date, decimal amount, Demo.SampleStatus status) => new()
    {
        Id = new Guid(number, 0, 0, [0, 0, 0, 0, 0, 0, 0, 0]),
        Number = $"2026-{number:000}",
        Customer = customer,
        Date = date,
        Amount = amount,
        Status = status,
    };
}
