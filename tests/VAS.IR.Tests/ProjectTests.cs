using VAS.Core.Identity;
using VAS.IR;
using Xunit;

namespace VAS.IR.Tests;

public class ProjectTests
{
    [Fact]
    public void Project_ShouldInitializeCollections()
    {
        var project = new Project(EntityId.New(), "TestProject");
        Assert.Equal("TestProject", project.Name);
        Assert.NotNull(project.Modules);
        Assert.NotNull(project.Artifacts);
        Assert.NotNull(project.Symbols);
        Assert.NotNull(project.Connections);
        Assert.NotNull(project.Rules);
        Assert.NotNull(project.Metadata);
    }

    [Fact]
    public void Module_ShouldContainArtifacts()
    {
        var module = new Module(EntityId.New(), "CoreModule");
        var artifact = new Artifact(EntityId.New(), "UserService");
        module.Artifacts.Add(artifact);
        Assert.Single(module.Artifacts);
        Assert.Equal("UserService", module.Artifacts[0].Name);
    }
}