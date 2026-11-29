using System.Text.RegularExpressions;
using System.Xml.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace AR.ArchTests;

public class VerifyProjectsReferences : BaseTest
{
    private const string CoreAssemblyPrefix = "AR.Core.";

    private static readonly Architecture Architecture = new ArchLoader()
        .LoadFilteredDirectory(AppContext.BaseDirectory, $"{ApiAssembly}.dll")
        .LoadFilteredDirectory(AppContext.BaseDirectory, $"{CoreAssemblyPrefix}*.dll")
        .Build();

    [Fact]
    public void ApiProjectDoesNotReferenceCoreProjects()
    {
        var violations = XDocument.Load(Path.Combine(FindSolutionRoot(), ApiProject))
            .Descendants(ProjectReference)
            .Select(reference => reference.Attribute(IncludeAttribute)?.Value ?? string.Empty)
            .Where(include => Path.GetFileName(include.Replace('\\', '/')).StartsWith(CoreAssemblyPrefix, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.True(violations.Count == 0, $"{ApiAssembly} must not reference {CoreAssemblyPrefix}* projects:{Environment.NewLine}{string.Join(Environment.NewLine, violations)}");
    }

    [Fact]
    public void ApiCodeDoesNotUseCoreTypes() =>
        Types().That().ResideInAssemblyMatching($"^{Regex.Escape(ApiAssembly)},")
            .Should().NotDependOnAnyTypesThat().ResideInAssemblyMatching($"^{Regex.Escape(CoreAssemblyPrefix)}")
            .Because($"{ApiAssembly} talks to the Core layer only through AR.ApiServices")
            .Check(Architecture);
}
