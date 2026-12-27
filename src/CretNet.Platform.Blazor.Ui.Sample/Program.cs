using CretNet.Platform.Blazor.Ui.Extensions;
using CretNet.Platform.Blazor.Ui.Notifications;
using CretNet.Platform.Blazor.Ui.Sample.Examples;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<GalleryApp>("#app");
builder.Services.AddCretNetBlazorUi();
builder.Services.AddScoped<ICnNotificationClient, SampleNotifications>();
await builder.Build().RunAsync();
