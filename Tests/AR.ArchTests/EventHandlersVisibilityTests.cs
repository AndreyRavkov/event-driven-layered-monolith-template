using System.Text.RegularExpressions;
using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;
using Xunit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace AR.ArchTests;

public class EventHandlersVisibilityTests : BaseTest
{
    private const string EventHandlersAssembly = "AR.Core.EventHandlers";

    private static readonly Architecture Architecture = new ArchLoader()
        .LoadFilteredDirectory(AppContext.BaseDirectory, $"{EventHandlersAssembly}.dll")
        .Build();

    [Fact]
    public void EventHandlersClassesAreInternalSealed() =>
        Classes().That().ResideInAssemblyMatching($"^{Regex.Escape(EventHandlersAssembly)},")
            .Should().BeInternal()
            .AndShould().BeSealed()
            .Because($"every class in {EventHandlersAssembly} must be internal sealed")
            .Check(Architecture);
}
