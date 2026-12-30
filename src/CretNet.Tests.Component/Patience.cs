using System.Runtime.CompilerServices;
using Bunit;

namespace CretNet.Tests.Component;

/// <summary>
/// A machine that runs many tests at once can be busy for more than the second bUnit waits by default. A test that
/// waits for something gives it ten; one that passes gets no slower.
/// </summary>
internal static class Patience
{
    [ModuleInitializer]
    internal static void Set() => BunitContext.DefaultWaitTimeout = TimeSpan.FromSeconds(10);
}
