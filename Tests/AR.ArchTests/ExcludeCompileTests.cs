using System.Xml.Linq;
using Xunit;

namespace AR.ArchTests;

public class ExcludeCompileTests : BaseTest
{
    private const string ExcludeAssetsAttribute = "ExcludeAssets";
    private const string ExcludeAssetsValue = "compile";
    private const string PathAttribute = "Path";
    private const string Project = "Project";

    [Fact]
    public void EveryProjectReferenceExcludesCompileAssets()
    {
        var root = FindSolutionRoot();

        var violations = XDocument.Load(Path.Combine(root, SolutionFile))
            .Descendants(Project)
            .Select(project => Path.Combine(root, project.Attribute(PathAttribute)!.Value.Replace('\\', '/')))
            .SelectMany(csproj => XDocument.Load(csproj)
                .Descendants(ProjectReference)
                .Where(reference => !ExcludesCompile(reference))
                .Select(reference => $"{Path.GetFileName(csproj)} -> {reference.Attribute(IncludeAttribute)?.Value}"))
            .ToList();

        Assert.True(violations.Count == 0, $"{ProjectReference} without {ExcludeAssetsAttribute}='{ExcludeAssetsValue}':{Environment.NewLine}{string.Join(Environment.NewLine, violations)}");
    }

    private static bool ExcludesCompile(XElement reference) =>
        ((string?)reference.Attribute(ExcludeAssetsAttribute) ?? (string?)reference.Element(ExcludeAssetsAttribute) ?? string.Empty)
        .Split(';', StringSplitOptions.TrimEntries)
        .Contains(ExcludeAssetsValue, StringComparer.OrdinalIgnoreCase);
}
