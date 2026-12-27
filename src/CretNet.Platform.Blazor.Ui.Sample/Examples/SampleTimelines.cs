using CretNet.Platform.Blazor.Ui.Components;

namespace CretNet.Platform.Blazor.Ui.Sample.Examples;

/// <summary>The rows of the sample timelines, with a fixed day as today.</summary>
public static class SampleTimelines
{
    public static DateOnly Today { get; } = new(2026, 9, 24);

    public static IReadOnlyList<string> Months { get; } = ["jan", "feb", "mrt", "apr", "mei", "jun", "jul", "aug", "sep", "okt", "nov", "dec"];

    /// <summary>The phases of a project: one bar each.</summary>
    public static IReadOnlyList<CnTimelineRow> Phases { get; } =
    [
        new() { Label = "Ontwerp", From = new(2026, 1, 12), To = new(2026, 4, 30), Fill = 1, Value = "120 u", SecondValue = "€ 9.600" },
        new()
        {
            Label = "Uitvoering", Note = "fase 2", From = new(2026, 4, 1), To = new(2026, 10, 15), Fill = .8,
            Value = "310 u", ValueNote = "van 390 u", SecondValue = "€ 24.800",
        },
        new()
        {
            Label = "Meerwerk", From = new(2026, 6, 1), To = new(2026, 8, 31), Fill = 1.3, Tone = CnTimelineTone.Over,
            Value = "65 u", ValueNote = "van 50 u", ValueTone = CnTimelineTone.Over, SecondValue = "€ 5.200",
        },
        new()
        {
            Label = "Oplevering", From = new(2026, 11, 1), To = new(2026, 12, 15), Tone = CnTimelineTone.Pending,
            Value = "0 u", ValueNote = "van 40 u",
        },
        new() { Label = "Opleiding", Note = "nog te plannen", Value = "0 u", ValueNote = "van 8 u" },
        new() { Label = "Reserve", Note = "telt niet mee", Tone = CnTimelineTone.Muted, Value = "20 u", ValueTone = CnTimelineTone.Muted },
    ];

    /// <summary>Services with a purchase, a sales and a price lane.</summary>
    public static IReadOnlyList<CnTimelineRow> Services { get; } =
    [
        new() { Label = "Kantoor", Note = "contract C-0012", IsGroup = true, Key = "C-0012", SecondValue = "€ 612" },
        new()
        {
            Label = "Kantoorpakket", Note = "12 licenties", Key = "Kantoorpakket", Value = "01/10/2026", SecondValue = "€ 432",
            Lanes =
            [
                new()
                {
                    Label = "A", Thin = true, Segments =
                    [
                        Period(2025, 10, 2026, 9, CnTimelineSegmentTone.Purchase, "Aankoop tot en met september 2026"),
                        Period(2026, 9, 2027, 8, CnTimelineSegmentTone.Purchase, "Aankoop vanaf september 2026"),
                    ],
                },
                new()
                {
                    Label = "V", Segments =
                    [
                        Period(2025, 10, 2025, 12, CnTimelineSegmentTone.Billed, "Vierde kwartaal 2025, gefactureerd"),
                        Period(2026, 1, 2026, 3, CnTimelineSegmentTone.Billed, "Eerste kwartaal 2026, gefactureerd"),
                        Period(2026, 4, 2026, 6, CnTimelineSegmentTone.Billed, "Tweede kwartaal 2026, gefactureerd"),
                        Period(2026, 7, 2026, 9, CnTimelineSegmentTone.Concept, "Derde kwartaal 2026, factuur in concept"),
                        Period(2026, 10, 2026, 12, CnTimelineSegmentTone.Due, "Vierde kwartaal 2026, te factureren"),
                        Period(2027, 1, 2027, 8, CnTimelineSegmentTone.Later, "2027, voor later"),
                    ],
                },
                new()
                {
                    Label = "P", Segments =
                    [
                        Price(DateOnly.MinValue, new(2026, 9, 30), "€ 3,00 / maand", CnTimelineSegmentTone.Neutral) with { OpenStart = true },
                        Price(new(2026, 10, 1), new(2026, 12, 31), "€ 2,50 / maand", CnTimelineSegmentTone.Warn),
                        Price(new(2027, 1, 1), DateOnly.MaxValue, "€ 3,00 / maand", CnTimelineSegmentTone.Neutral) with { OpenEnd = true },
                    ],
                },
            ],
        },
        new()
        {
            Label = "Back-up", Note = "1 TB", Key = "Back-up", Value = "01/01/2027", SecondValue = "€ 180",
            Lanes =
            [
                new() { Label = "A", Thin = true, Segments = [Period(2025, 7, 2026, 6, CnTimelineSegmentTone.Purchase, "Aankoop tot en met juni 2026")] },
                new()
                {
                    Label = "V", Segments =
                    [
                        Period(2025, 7, 2026, 6, CnTimelineSegmentTone.Billed, "Tot en met juni 2026, gefactureerd"),
                        Period(2026, 7, 2026, 12, CnTimelineSegmentTone.Uncovered, "Juli tot en met december 2026, niet gedekt"),
                        Period(2027, 1, 2027, 6, CnTimelineSegmentTone.Later, "Eerste helft 2027, voor later"),
                    ],
                },
            ],
        },
    ];

    /// <summary>Contracts over a few years, for a timeline that scrolls.</summary>
    public static IReadOnlyList<CnTimelineRow> Contracts { get; } =
    [
        new()
        {
            Label = "Onderhoud lift", Value = "01/01/2027", SecondValue = "€ 1.450",
            Lanes =
            [
                new()
                {
                    Segments =
                    [
                        Price(new(2026, 6, 1), new(2026, 12, 31), "€ 1.400", CnTimelineSegmentTone.Billed),
                        Price(new(2027, 1, 1), new(2027, 12, 31), "€ 1.450", CnTimelineSegmentTone.Concept),
                        Price(new(2028, 1, 1), new(2028, 12, 31), "€ 1.450", CnTimelineSegmentTone.Later),
                        Price(new(2029, 1, 1), new(2029, 12, 31), "€ 1.450", CnTimelineSegmentTone.Later),
                    ],
                },
            ],
        },
        new()
        {
            Label = "Alarmcentrale", Value = "01/10/2026", SecondValue = "€ 320",
            Lanes =
            [
                new()
                {
                    Segments =
                    [
                        Price(new(2026, 6, 1), new(2026, 9, 30), "€ 310", CnTimelineSegmentTone.Billed),
                        Period(2026, 10, 2027, 9, CnTimelineSegmentTone.Due, "Oktober 2026 tot en met september 2027, te factureren"),
                        Price(new(2027, 10, 1), new(2028, 9, 30), "€ 320", CnTimelineSegmentTone.Later),
                        Price(new(2028, 10, 1), new(2029, 9, 30), "€ 320", CnTimelineSegmentTone.Later),
                    ],
                },
            ],
        },
        new()
        {
            Label = "Schoonmaak", SecondValue = "€ 2.880",
            Lanes = [new() { Segments = [Price(new(2026, 6, 1), DateOnly.MaxValue, "€ 240 / maand", CnTimelineSegmentTone.Neutral) with { OpenEnd = true }] }],
        },
    ];

    private static CnTimelineSegment Period(int fromYear, int fromMonth, int toYear, int toMonth, CnTimelineSegmentTone tone, string title) => new()
    {
        From = new(fromYear, fromMonth, 1),
        To = new DateOnly(toYear, toMonth, 1).AddMonths(1).AddDays(-1),
        Tone = tone,
        Title = title,
        Key = title,
    };

    private static CnTimelineSegment Price(DateOnly from, DateOnly to, string price, CnTimelineSegmentTone tone) => new()
    {
        From = from,
        To = to,
        Tone = tone,
        Text = price,
        Title = $"Prijs: {price}",
        Key = $"{price} vanaf {from:yyyy-MM-dd}",
    };
}
