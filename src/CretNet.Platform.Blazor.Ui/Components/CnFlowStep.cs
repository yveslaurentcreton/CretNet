namespace CretNet.Platform.Blazor.Ui.Components;

/// <summary>Lifecycle state of one <see cref="CnFlowRail"/> step.</summary>
public enum CnFlowState
{
    Pending,
    Current,
    Done,
}

/// <summary>One step of a <see cref="CnFlowRail"/>: a short label, a line below it (an amount, a
/// count), its state, and what a click opens.</summary>
public sealed record CnFlowStep(string Label, string? Detail, CnFlowState State, Action? OnClick = null)
{
    /// <summary>How far this step is, from 0 to 1, for a row with <see cref="CnFlowRail.Marks"/>.
    /// Without it a step that is done counts as 1 and every other as 0.</summary>
    public double? Done { get; init; }
}
