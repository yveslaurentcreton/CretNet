using System.Text.Json;
using Microsoft.JSInterop;

namespace CretNet.Tests.Component.Catalogue;

/// <summary>A browser that has nothing stored and nothing to measure.</summary>
internal sealed class CatalogueJsRuntime : IJSRuntime, IJSObjectReference
{
    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
        InvokeAsync<TValue>(identifier, CancellationToken.None, args);

    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
    {
        if (this is TValue module)
        {
            return ValueTask.FromResult(module);
        }

        var answer = identifier switch
        {
            "cnTheme.load" => "{}",
            "centreOf" => "[]",
            _ => null,
        };
        return ValueTask.FromResult(answer is null ? default! : JsonSerializer.Deserialize<TValue>(answer)!);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
