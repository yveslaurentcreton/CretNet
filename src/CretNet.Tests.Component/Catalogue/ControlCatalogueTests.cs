using CretNet.Platform.Blazor.Ui.Components;
using Microsoft.AspNetCore.Components;
using Shouldly;

namespace CretNet.Tests.Component.Catalogue;

public sealed class ControlCatalogueTests
{
    private const string UpdateVariable = "CN_UPDATE_CATALOGUE";

    [Fact]
    public void SamplePage_ShowsEveryPublicControl()
    {
        var controls = typeof(CnButton).Assembly.GetExportedTypes()
            .Where(type => type.IsAssignableTo(typeof(IComponent)) && !type.IsAbstract && !type.Name.StartsWith('_'));

        var missing = controls.Except(ControlCatalogue.Current.Controls).Select(type => type.Name).Order();

        missing.ShouldBeEmpty(
            "Every public control has an example on the sample page. Add one to Demo.razor, and to "
            + "ControlCatalogue.OpenStates when the control only shows after a click.");
    }

    [Fact]
    public void StaticCatalogue_IsUpToDate()
    {
        var file = Path.Combine(RepositoryRoot(), "docs", "control-catalogue.html");
        if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
        {
            File.WriteAllText(file, ControlCatalogue.Current.Html);
        }

        var isUpToDate = File.Exists(file) && File.ReadAllText(file).ReplaceLineEndings("\n") == ControlCatalogue.Current.Html;

        isUpToDate.ShouldBeTrue(
            "A control, its example or a style changed. Update its example in Demo.razor where needed, renew the file with "
            + $"{UpdateVariable}=1 dotnet test src/CretNet.Tests.Component, look at it in a browser and commit it with the change.");
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(directory.FullName, "src", "CretNet.slnx")))
        {
            directory = directory.Parent ?? throw new DirectoryNotFoundException("The tests run outside the repository.");
        }

        return directory.FullName;
    }
}
