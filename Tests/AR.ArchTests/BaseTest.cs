namespace AR.ArchTests;

public class BaseTest
{
    protected const string SolutionFile = "AR.slnx";
    protected const string ApiProject = "API/AR.API/AR.API.csproj";
    protected const string ApiAssembly = "AR.API";
    protected const string ProjectReference = "ProjectReference";
    protected const string IncludeAttribute = "Include";

    protected string FindSolutionRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, SolutionFile)))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException($"{SolutionFile} not found above {AppContext.BaseDirectory}");
    }
}
