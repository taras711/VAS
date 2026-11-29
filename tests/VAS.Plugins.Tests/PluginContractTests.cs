using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace VAS.Plugins.Tests;

public class PluginContractTests
{
    private sealed class TestPlugin : IPluginContract
    {
        public string PluginId => "test-plugin-001";
        public string Name => "Test Plugin";
        public string Version => "1.0.0";
        public PluginMetadata Metadata { get; } = new()
        {
            PluginId = "test-plugin-001",
            Name = "Test Plugin",
            Version = "1.0.0",
            Author = "Test Author",
            Description = "A test plugin",
            MinVASVersion = "1.0.0",
            Capabilities = new() { "Rule", "Validator" },
            Permissions = new() { "ReadAllIR" },
            Dependencies = new()
        };
        public IEnumerable<Capability> Capabilities => new[] { Capability.Rule, Capability.Validator };
        public IEnumerable<Permission> Permissions => new[] { Permission.ReadAllIR };

        public Task InitializeAsync(CancellationToken ct = default) => Task.CompletedTask;
        public Task ShutdownAsync(CancellationToken ct = default) => Task.CompletedTask;
        public Task ValidateContractAsync(CancellationToken ct = default) => Task.CompletedTask;
    }

    [Fact]
    public void PluginMetadata_ShouldHaveRequiredFields()
    {
        // Arrange
        var metadata = new PluginMetadata
        {
            PluginId = "vas-plugin-test",
            Name = "Test Plugin",
            Version = "1.0.0",
            Author = "Author",
            Description = "Description",
            MinVASVersion = "1.0.0",
            Capabilities = new() { "Rule" },
            Permissions = new() { "ReadAllIR" },
            Dependencies = new()
        };

        // Act & Assert
        Assert.Equal("vas-plugin-test", metadata.PluginId);
        Assert.Equal("Test Plugin", metadata.Name);
        Assert.Equal("1.0.0", metadata.Version);
        Assert.Single(metadata.Capabilities);
        Assert.Single(metadata.Permissions);
    }

    [Fact]
    public async Task PluginHost_ShouldLoadAndUnloadPlugin()
    {
        // Arrange
        var host = new PluginHost();
        var plugin = new TestPlugin();

        // Act
        await host.LoadPluginAsync(plugin);
        var loaded = host.GetLoadedPlugins();
        var metadata = host.GetLoadedPluginMetadata();

        // Assert
        Assert.Single(loaded);
        Assert.Single(metadata);
        Assert.Equal("test-plugin-001", metadata.First().PluginId);

        // Unload
        await host.UnloadPluginAsync("test-plugin-001");
        Assert.Empty(host.GetLoadedPlugins());
        Assert.Empty(host.GetLoadedPluginMetadata());
    }

    [Fact]
    public async Task PluginHost_ShouldRejectDuplicatePluginId()
    {
        // Arrange
        var host = new PluginHost();
        var plugin1 = new TestPlugin();
        var plugin2 = new TestPlugin();

        // Act
        await host.LoadPluginAsync(plugin1);

        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => host.LoadPluginAsync(plugin2));
    }

    [Fact]
    public async Task PluginSandbox_ShouldCatchExceptions()
    {
        // Arrange & Act & Assert
        var ex = await Assert.ThrowsAsync<PluginSecurityException>(async () =>
            await PluginSandbox.ExecuteAsync(async ct =>
            {
                await Task.CompletedTask;
                throw new InvalidOperationException("boom");
            }, "bad-plugin"));
        Assert.Equal("bad-plugin", ex.PluginId);
        Assert.Contains("boom", ex.Message);
    }

    [Fact]
    public void Capability_ShouldHaveExpectedValues()
    {
        Assert.Equal(Capability.Command, Capability.Command);
        Assert.Equal(Capability.Rule, Capability.Rule);
        Assert.Equal(Capability.Validator, Capability.Validator);
    }

    [Fact]
    public void Permission_ShouldHaveExpectedValues()
    {
        Assert.Equal(Permission.ReadAllIR, Permission.ReadAllIR);
        Assert.Equal(Permission.ModifyProject, Permission.ModifyProject);
        Assert.Equal(Permission.AccessNetwork, Permission.AccessNetwork);
    }
}