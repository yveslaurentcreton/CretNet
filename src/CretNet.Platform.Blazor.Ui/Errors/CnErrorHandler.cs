using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CretNet.Platform.Blazor.Ui.Errors;

/// <summary>What stands where something went wrong: what happened, and what to do about it.</summary>
public sealed record CnErrorWords(string Title, string Text)
{
    /// <summary>What the button does when trying again would not help, such as signing in.</summary>
    public CnErrorAction? Action { get; init; }
}

/// <summary>A button of the host's own beside the words for an error.</summary>
public sealed record CnErrorAction(string Label, Func<Task> Run);

/// <summary>
/// Hears of every error that a control keeps to its own place, and says what stands there. Register one of your own to
/// log it your way, or to say what your server answered.
/// </summary>
public interface ICnErrorHandler
{
    /// <summary>Called once for each error.</summary>
    /// <param name="exception">What went wrong.</param>
    /// <param name="part">The name of the part it happened in, such as "Timer". Null for a page, a window or a list.</param>
    CnErrorWords Handle(Exception exception, string? part);
}

/// <summary>Logs the error, and says in general words that there is no answer or that something went wrong.</summary>
public class CnErrorHandler(ILogger<CnErrorHandler>? logger = null) : ICnErrorHandler
{
    /// <inheritdoc />
    public virtual CnErrorWords Handle(Exception exception, string? part)
    {
        logger?.LogError(exception, "Something went wrong in {Part}", part ?? "a page, a window or a list");
        return Words(exception, part);
    }

    /// <summary>The general words for an error.</summary>
    protected static CnErrorWords Words(Exception exception, string? part) => exception is HttpRequestException
        ? new(CnLabels.NoAnswer, CnLabels.NoAnswerText)
        : new(part is null ? CnLabels.WentWrong : string.Format(CnLabels.WentWrongIn, part), CnLabels.WentWrongText);

    /// <summary>The handler of the host, or this one for a host that registered none.</summary>
    internal static CnErrorWords Handle(IServiceProvider services, Exception exception, string? part = null) =>
        (services.GetService<ICnErrorHandler>() ?? new CnErrorHandler(services.GetService<ILogger<CnErrorHandler>>())).Handle(exception, part);
}
