using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CretNet.Platform.Blazor.Ui.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the services behind the Cn component set.
    /// </summary>
    /// <remarks>
    /// Registrations appear here as the components that need them arrive
    /// (theme service, dialog service, …). The call site is stable from day
    /// one so consumers wire it once and never chase this signature.
    /// </remarks>
    /// <param name="accent">
    /// This host's accent, used until the user picks one. Omit it and every
    /// first visit opens in <see cref="Theme.CnThemeService.DefaultAccent"/>. With
    /// <see cref="Theme.CnThemeService.AccentOfLook"/> the host's look decides it.
    /// </param>
    public static IServiceCollection AddCretNetBlazorUi(this IServiceCollection services, string? accent = null)
    {
        services.AddScoped(provider => new Theme.CnThemeService(
            provider.GetRequiredService<Microsoft.JSInterop.IJSRuntime>(), accent));
        services.AddScoped<Dialogs.CnDialogService>();
        services.AddScoped<Touch.CnTouch>();
        services.AddScoped<Toasts.CnToastService>();
        services.AddScoped<Navigation.CnBreadcrumbService>();

        // A host that has words of its own registers its handler, before or after this call.
        services.TryAddScoped<Errors.ICnErrorHandler, Errors.CnErrorHandler>();

        // The inbox needs a transport the host owns; without one there is
        // nothing to keep state about, so the state only registers when a
        // client has been registered before this call.
        services.AddScoped<Notifications.CnNotificationState>();
        return services;
    }
}
