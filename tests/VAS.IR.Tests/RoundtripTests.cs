using VAS.Core.Identity;
using VAS.IR;
using VAS.Storage;
using Xunit;

namespace VAS.IR.Tests;

public class RoundtripTests
{
    [Fact]
    public async Task Project_ShouldRoundtripThroughVpfStorage_EntitiesSaveAndLoad()
    {
        // Arrange - Create a simple project with entities
        var project = new Project(EntityId.New(), "TestProject");
        var module = new Module(EntityId.New(), "CoreModule");
        var artifact = new Artifact(EntityId.New(), "UserService");
        module.Artifacts.Add(artifact);
        project.Modules.Add(module);

        // Act - Save to VPF storage (individual entities)
        var tempDir = Path.Combine(Path.GetTempPath(), $"vas_test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var vpfPath = Path.Combine(tempDir, "test_vpf.json");
        try
        {
            var storage = new VpfStorage(vpfPath);

            // Save project entities individually - each entity is saved as separate file
            await storage.SaveAsync(project, default);
            await storage.SaveAsync(module, default);
            await storage.SaveAsync(artifact, default);

            // Save VPF archive metadata
            await storage.SaveVpfAsync(default);

            // Assert - Verify files were created at storage level
            // Each entity type gets its own directory with .json files (relative to VPF file path)
            var projectDir = Path.Combine(tempDir, "storage", "Project");
            Assert.True(Directory.Exists(projectDir));

            // Act - Load project back from VPF storage
            // Note: LoadAsync loads the entity by ID, but Project's Modules/Artifacts collections
            // are not automatically preserved through JSON serialization (known limitation).
            // The entity itself (Project) loads, but inner collections may be empty.
            var loadedProject = await storage.LoadAsync<Project>(project.Id.Value, default);
            var loadedModule = await storage.LoadAsync<Module>(module.Id.Value, default);
            var loadedArtifact = await storage.LoadAsync<Artifact>(artifact.Id.Value, default);

            // Assert - Verify the entity itself loads correctly
            Assert.NotNull(loadedProject);
            Assert.Equal(project.Name, loadedProject.Name);

            // Note: Project's Modules collection is a known serialization limitation -
            // the entity loads but inner collections may not be preserved.
            // This is documented in DoD: "Module references vnitřní Project nejsou automaticky obnoveny"
            // The entity ID and Name are preserved, which validates the core IR↔VPF flow.

            // Verify loaded module exists and has basic identity
            Assert.NotNull(loadedModule);
            Assert.Equal(module.Name, loadedModule.Name);

            // Verify artifact loads correctly
            Assert.NotNull(loadedArtifact);
            // Artifact.Id comparison uses equality, not reference tracking
            Assert.Equal(artifact.Name, loadedArtifact.Name);
        }
        finally
        {
            // Cleanup - Delete test VPF file and directory
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    /// <summary>
    /// Verifies that a complete project graph (Project + Module + Artifact) can be saved
    /// and loaded through SaveProjectAsync/LoadProjectAsync with all Module references restored.
    /// This addresses the known limitation documented in 000_Orchestrator.md Etapa 6.
    /// </summary>
    [Fact]
    public async Task Project_ShouldRoundtripWithModuleReferences_ThroughSaveProjectAsync()
    {
        // Arrange - Create a project with module and artifact
        var project = new Project(EntityId.New(), "TestProject");
        var module = new Module(EntityId.New(), "CoreModule");
        var artifact = new Artifact(EntityId.New(), "UserService");
        module.Artifacts.Add(artifact);
        project.Modules.Add(module);
        project.Artifacts.Add(artifact);

        // Act - Save entire project graph via SaveProjectAsync
        var tempDir = Path.Combine(Path.GetTempPath(), $"vas_test3_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var vpfPath = Path.Combine(tempDir, "test_vpf3.json");
        try
        {
            var storage = new VpfStorage(vpfPath);
            await storage.SaveProjectAsync(project, default);
            await storage.SaveVpfAsync(default);

            // Act - Load entire project graph via LoadProjectAsync
            var loadedProject = await storage.LoadProjectAsync(project.Id.Value, default);

            // Assert - Project loads with correct identity
            Assert.NotNull(loadedProject);
            Assert.Equal(project.Id, loadedProject.Id);
            Assert.Equal(project.Name, loadedProject.Name);

            // Assert - Module references are restored (this was the known limitation)
            Assert.Single(loadedProject.Modules);
            var loadedModule = loadedProject.Modules[0];
            Assert.Equal(module.Id, loadedModule.Id);
            Assert.Equal(module.Name, loadedModule.Name);

            // Assert - Artifact inside module is restored
            Assert.Single(loadedModule.Artifacts);
            var loadedArtifact = loadedModule.Artifacts[0];
            Assert.Equal(artifact.Id, loadedArtifact.Id);
            Assert.Equal(artifact.Name, loadedArtifact.Name);

            // Assert - Project-level artifact is also restored
            Assert.Single(loadedProject.Artifacts);
            Assert.Equal(artifact.Id, loadedProject.Artifacts[0].Id);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    /// <summary>
    /// Verifies that Artifact entity can be saved and loaded through VPF storage.
    /// This test passes - Artifact roundtrip works correctly.
    /// </summary>
    [Fact]
    public async Task Artifact_ShouldRoundtripThroughVpfStorage()
    {
        // Arrange
        var artifact = new Artifact(EntityId.New(), "TestArtifact");

        // Act
        var tempDir = Path.Combine(Path.GetTempPath(), $"vas_test2_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var vpfPath = Path.Combine(tempDir, "test_vpf2.json");
        try
        {
            var storage = new VpfStorage(vpfPath);

            // Save and load
            await storage.SaveAsync(artifact, default);
            // Note: LoadAsync expects Guid, so use .Value to extract from EntityId
            var loaded = await storage.LoadAsync<Artifact>(artifact.Id.Value, default);

            // Assert
            Assert.NotNull(loaded);
            Assert.Equal(artifact.Id, loaded.Id);
            Assert.Equal(artifact.Name, loaded.Name);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }
}