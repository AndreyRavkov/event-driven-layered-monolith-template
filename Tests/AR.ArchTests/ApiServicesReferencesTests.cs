using System.Text.RegularExpressions;
using System.Xml.Linq;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace AR.ArchTests;

public class ApiServicesReferencesTests : BaseTest
{
    private const string ApiServicesProject = "API/AR.ApiServices/AR.ApiServices.csproj";
    private const string ApiServicesAssembly = "AR.ApiServices";
    private const string CoreAssemblyPrefix = "AR.Core.";

    private static readonly string[] AllowedCoreAssemblies = ["AR.Core.AppServices", "AR.Core.DI"];

    private static readonly Architecture Architecture = new ArchLoader()
        .LoadFilteredDirectory(AppContext.BaseDirectory, $"{ApiServicesAssembly}.dll")
        .LoadFilteredDirectory(AppContext.BaseDirectory, $"{CoreAssemblyPrefix}*.dll")
        .Build();

    [Fact]
    public void ApiServicesProjectReferencesOnlyAllowedCoreProjects()
    {
        var violations = XDocument.Load(Path.Combine(FindSolutionRoot(), ApiServicesProject))
            .Descendants(ProjectReference)
            .Select(reference => Path.GetFileNameWithoutExtension((reference.Attribute(IncludeAttribute)?.Value ?? string.Empty).Replace('\\', '/')))
            .Where(project => project.StartsWith(CoreAssemblyPrefix, StringComparison.OrdinalIgnoreCase))
            .Where(project => !AllowedCoreAssemblies.Contains(project, StringComparer.OrdinalIgnoreCase))
            .ToList();

        Assert.True(violations.Count == 0, $"{ApiServicesAssembly} may reference only {string.Join(", ", AllowedCoreAssemblies)} from {CoreAssemblyPrefix}*:{Environment.NewLine}{string.Join(Environment.NewLine, violations)}");
    }

    [Fact]
    public void ApiServicesCodeUsesOnlyAllowedCoreTypes() =>
        Types().That().ResideInAssemblyMatching($"^{Regex.Escape(ApiServicesAssembly)},")
            .Should().NotDependOnAnyTypesThat().ResideInAssemblyMatching(
                $"^{Regex.Escape(CoreAssemblyPrefix)}(?!({string.Join('|', AllowedCoreAssemblies.Select(assembly => Regex.Escape(assembly[CoreAssemblyPrefix.Length..])))}),)")
            .Because($"{ApiServicesAssembly} may use only {string.Join(", ", AllowedCoreAssemblies)} from {CoreAssemblyPrefix}*")
            .Check(Architecture);
}
