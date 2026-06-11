using Application.Common.Interfaces;
using Application.Features.Servers.Commands;
using Application.Features.Servers.Handlers;
using Domain.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace UnitTests.Features.Servers;

public class CreateServerHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly CreateServerHandler _handler;

    public CreateServerHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _handler = new CreateServerHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewServerId()
    {

        var servers = new List<Server>().AsQueryable();
        var serverSet = CreateMockDbSet(servers);
        serverSet.Setup(s => s.AddAsync(It.IsAny<Server>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Server s, CancellationToken _) => null!);

        var alertRules = new List<AlertRule>().AsQueryable();
        var alertRuleSet = CreateMockDbSet(alertRules);

        _contextMock.Setup(c => c.Servers).Returns(serverSet.Object);
        _contextMock.Setup(c => c.AlertRules).Returns(alertRuleSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new CreateServerCommand("Test Server", "192.168.1.1", 80, "Test desc", "Production", "web");

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesDefaultAlertRules()
    {

        var servers = new List<Server>().AsQueryable();
        var serverSet = CreateMockDbSet(servers);
        serverSet.Setup(s => s.AddAsync(It.IsAny<Server>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Server s, CancellationToken _) => null!);

        var addedRules = new List<AlertRule>();
        var alertRuleSet = CreateMockDbSet(addedRules.AsQueryable());
        alertRuleSet.Setup(s => s.AddRangeAsync(It.IsAny<IEnumerable<AlertRule>>(), It.IsAny<CancellationToken>()))
            .Callback<IEnumerable<AlertRule>, CancellationToken>((rules, _) => addedRules.AddRange(rules))
            .Returns(Task.CompletedTask);

        _contextMock.Setup(c => c.Servers).Returns(serverSet.Object);
        _contextMock.Setup(c => c.AlertRules).Returns(alertRuleSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new CreateServerCommand("Test Server", "192.168.1.1", 80, null, null, null);

        await _handler.Handle(command, CancellationToken.None);

        addedRules.Should().HaveCount(4);
    }

    private static Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
    {
        var mockSet = new Mock<DbSet<T>>();
        mockSet.As<IAsyncEnumerable<T>>()
            .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<T>(data.Provider));
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        return mockSet;
    }
}
