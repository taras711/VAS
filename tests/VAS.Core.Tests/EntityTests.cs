using VAS.Core.Entities;
using VAS.Core.Identity;
using Xunit;

namespace VAS.Core.Tests;

public class EntityTests
{
    [Fact]
    public void EntityBase_ShouldHaveUniqueId()
    {
        var e1 = new TestEntity(EntityId.New());
        var e2 = new TestEntity(EntityId.New());
        Assert.NotEqual(e1.Id, e2.Id);
        Assert.NotEqual(EntityId.Empty(), e1.Id);
    }

    [Fact]
    public void EntityBase_ShouldHaveCreatedAt()
    {
        var e = new TestEntity(EntityId.New());
        Assert.True(e.CreatedAt <= DateTimeOffset.UtcNow);
    }

    private class TestEntity : EntityBase
    {
        public TestEntity(EntityId id) : base(id) { }
    }
}