using CretNet.Platform.Blazor.Ui.Components;
using CretNet.Platform.Blazor.Ui.Sample.Gallery;
using Microsoft.AspNetCore.Components;
using Shouldly;

namespace CretNet.Tests.Component.Gallery;

public sealed class GalleryTests
{
    private const string UpdateVariable = "CN_UPDATE_GALLERY";

    [Fact]
    public void Gallery_ShowsEveryPublicControl()
    {
        var missing = PublicControls().Except(GalleryFiles.Current.Shown).Select(GalleryEntry.NameOf).Order();

        missing.ShouldBeEmpty("Every public control appears in an example of the gallery. Add one under Examples and list it in GalleryCatalogue.");
    }

    [Fact]
    public void Gallery_ListsEveryPublicControlOnce()
    {
        var listed = GalleryCatalogue.Entries.SelectMany(entry => entry.Controls).ToList();

        PublicControls().Except(listed).Select(GalleryEntry.NameOf).Order()
            .ShouldBeEmpty("Every public control belongs to an entry of the gallery, so its options are listed there.");
        listed.GroupBy(control => control).Where(group => group.Count() > 1).Select(group => GalleryEntry.NameOf(group.Key))
            .ShouldBeEmpty("A control belongs to one entry only.");
    }

    [Fact]
    public void Gallery_ExplainsEveryOption()
    {
        var unexplained = GalleryCatalogue.Entries.SelectMany(entry => entry.Controls).Distinct()
            .SelectMany(control => GalleryOptions.Of(control).Select(option => (Name: $"{GalleryEntry.NameOf(control)}.{option.Name}", option.Explanation)))
            .Concat(GalleryOptions.OfEveryInput.Select(option => (Name: $"CnInputBase.{option.Name}", option.Explanation)))
            .Where(option => string.IsNullOrWhiteSpace(option.Explanation))
            .Select(option => option.Name);

        unexplained.ShouldBeEmpty("The gallery shows the documentation comment of every option. Write a <summary> on the parameter.");
    }

    [Theory]
    [InlineData("gallery.html")]
    [InlineData("control-catalogue.html")]
    public void StaticPage_IsUpToDate(string name)
    {
        var expected = name == "gallery.html" ? GalleryFiles.Current.Gallery : GalleryFiles.Current.Catalogue;
        var file = Path.Combine(RepositoryRoot(), "docs", name);
        if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
        {
            File.WriteAllText(file, expected);
        }

        var isUpToDate = File.Exists(file) && File.ReadAllText(file).ReplaceLineEndings("\n") == expected;

        isUpToDate.ShouldBeTrue(
            $"docs/{name} no longer matches the controls, their examples or their styles. Update the example where needed, renew the pages with "
            + $"{UpdateVariable}=1 dotnet test src/CretNet.Tests.Component, look at them in a browser and commit them with the change.");
    }

    private static IEnumerable<Type> PublicControls() =>
        typeof(CnButton).Assembly.GetExportedTypes()
            .Where(type => type.IsAssignableTo(typeof(IComponent)) && !type.IsAbstract && !type.Name.StartsWith('_'));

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
