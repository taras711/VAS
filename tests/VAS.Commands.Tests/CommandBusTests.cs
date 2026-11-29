using VAS.Commands;
using VAS.Governance;
using VAS.Workspace;
using VAS.Core.Identity;
using VAS.IR;
using Xunit;

namespace VAS.Commands.Tests;

/// <summary>
/// Test double implementing IWorkspace for command bus testing.
/// </summary>
internal class TestWorkspace : IWorkspace
{
    public Project? CurrentProject { get; set; } = new Project(EntityId.New(), "Test");

    public IView? ActiveView { get; set; }
    public void OpenProject(Project project) { CurrentProject = project; }

    public ContextManager ContextManager { get; } = new ContextManager();
}

public class CommandBusTests
{
    private readonly IRuleEngine _ruleEngine = new RuleEngine();
    private readonly IWorkspace _workspace = new TestWorkspace();

    [Fact]
    public async Task SendAsync_UnregisteredCommand_ShouldReturnFailure()
    {
        var bus = new CommandBus(_ruleEngine, _workspace);
        var cmd = new TestCommand();
        var result = await bus.SendAsync(cmd);

        Assert.False(result.IsSuccess);
        Assert.Single(result.Errors);
        Assert.Equal("HandlerNotFound", result.Errors[0].Code);
    }

    [Fact]
    public async Task SendAsync_RegisteredCommand_ShouldReturnSuccess()
    {
        var bus = new CommandBus(_ruleEngine, _workspace);
        bus.RegisterHandler(new TestCommandHandler());
        var cmd = new TestCommand { ResultValue = 42 };
        var result = await bus.SendAsync(cmd);

        Assert.True(result.IsSuccess);
    }

    private class TestCommand : Command { public int ResultValue { get; set; } }
    private class TestCommandHandler : ICommandHandler<TestCommand>
    {
        public Task<CommandResult> HandleAsync(TestCommand command, CancellationToken ct = default)
        {
            return Task.FromResult(CommandResult.Success(command.ResultValue));
        }
    }
}