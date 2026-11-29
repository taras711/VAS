using System.Collections.Generic;
using System.Threading.Tasks;
using VAS.Core.Identity;
using VAS.Core.Results;
using VAS.IR;
using Xunit;

namespace VAS.Governance.Tests;

public class GovernanceSystemTests
{
    [Fact]
    public async Task GovernanceSystem_ShouldPassWhenNoViolations()
    {
        // Arrange
        var engine = new RuleEngine();
        var governance = new GovernanceSystem(engine);
        var project = new Project(EntityId.New(), "ValidProject");

        // Act
        var result = await governance.EvaluateAsync(project);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task GovernanceSystem_ShouldDetectCircularDependencies()
    {
        // Arrange
        var engine = new RuleEngine();
        var governance = new GovernanceSystem(engine);

        var artifactA = new Artifact(EntityId.New(), "ArtifactA");
        var artifactB = new Artifact(EntityId.New(), "ArtifactB");
        var project = new Project(EntityId.New(), "CyclicProject");
        project.Artifacts.Add(artifactA);
        project.Artifacts.Add(artifactB);
        project.Connections.Add(new Connection(EntityId.New(), artifactA.Id, artifactB.Id));
        project.Connections.Add(new Connection(EntityId.New(), artifactB.Id, artifactA.Id));

        // Act
        var result = await governance.EvaluateAsync(project);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Code == "GOV-DEP-001");
    }

    [Fact]
    public async Task GovernanceSystem_ShouldDetectNamingViolations()
    {
        // Arrange
        var engine = new RuleEngine();
        var governance = new GovernanceSystem(engine);

        var project = new Project(EntityId.New(), "validproject"); // non-PascalCase
        project.Modules.Add(new Module(EntityId.New(), "validModule")); // non-PascalCase

        // Act
        var result = await governance.EvaluateAsync(project);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains(result.Errors, e => e.Code == "GOV-NAM-001");
    }

    [Fact]
    public void GovernanceSystem_ShouldHaveDefaultProfiles()
    {
        // Arrange
        var engine = new RuleEngine();
        var governance = new GovernanceSystem(engine);

        // Act
        var dev = governance.GetProfile("GOV-PROF-DEV");
        var prod = governance.GetProfile("GOV-PROF-PROD");
        var ent = governance.GetProfile("GOV-PROF-ENT");

        // Assert
        Assert.NotNull(dev);
        Assert.NotNull(prod);
        Assert.NotNull(ent);
        Assert.Equal(EnforcementMode.Passive, dev!.EnforcementMode);
        Assert.Equal(EnforcementMode.Strict, prod!.EnforcementMode);
        Assert.Equal(EnforcementMode.Enterprise, ent!.EnforcementMode);
    }

    [Fact]
    public void GovernanceSystem_ShouldRecordAudit()
    {
        // Arrange
        var engine = new RuleEngine();
        var governance = new GovernanceSystem(engine);

        // Act
        var record = new AuditRecord
        {
            Actor = "test-user",
            Action = "TestAction",
            Reason = "Test reason",
            Result = ValidationResult.Success()
        };
        governance.RecordAudit(record);
        var records = governance.GetAuditRecords();

        // Assert
        Assert.Single(records);
        Assert.Equal("test-user", records.First().Actor);
    }

    [Fact]
    public void Enforcement_ShouldBlockInStrictMode()
    {
        // Arrange
        var governance = new GovernanceSystem(new RuleEngine());
        var result = ValidationResult.Failure(new Error("TEST-001", "Test violation", ErrorSeverity.Error));

        // Act
        var action = governance.Enforce(result, EnforcementMode.Strict);

        // Assert
        Assert.Equal(EnforcementAction.Block, action);
    }

    [Fact]
    public void Enforcement_ShouldAllowInPassiveMode()
    {
        // Arrange
        var governance = new GovernanceSystem(new RuleEngine());
        var result = ValidationResult.Failure(new Error("TEST-001", "Test violation", ErrorSeverity.Error));

        // Act
        var action = governance.Enforce(result, EnforcementMode.Passive);

        // Assert
        Assert.Equal(EnforcementAction.Allow, action);
    }

    [Fact]
    public void GovernanceProfile_ShouldHaveBuiltInProfiles()
    {
        // Assert
        Assert.True(GovernanceProfile.Development.IsBuiltIn);
        Assert.True(GovernanceProfile.Production.IsBuiltIn);
        Assert.True(GovernanceProfile.Enterprise.IsBuiltIn);
        Assert.True(GovernanceProfile.SecurityHardened.IsBuiltIn);
        Assert.True(GovernanceProfile.RegulatedIndustry.IsBuiltIn);
    }
}