using Application.Common.Interfaces;
using Application.Features.Alerts.Commands;
using Application.Features.Alerts.Handlers;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace UnitTests.Features.Alerts;

public class AcknowledgeAlertHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly AcknowledgeAlertHandler _handler;

    public AcknowledgeAlertHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _handler = new AcknowledgeAlertHandler(_contextMock.Object);
    }

    [Fact]
    public async Task Handle_ValidAlert_SetsAcknowledged()
    {

        var alertId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var alert = new Alert { Id = alertId, IsAcknowledged = false, Title = "Test", Message = "Test", ServerId = Guid.NewGuid(), TriggeredAt = DateTime.UtcNow, CreatedAt = DateTime.UtcNow };
        var alerts = new List<Alert> { alert }.AsQueryable();
        var alertSet = CreateMockDbSet(alerts);

        _contextMock.Setup(c => c.Alerts).Returns(alertSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _handler.Handle(new AcknowledgeAlertCommand(alertId, userId), CancellationToken.None);

        alert.IsAcknowledged.Should().BeTrue();
        alert.AcknowledgedByUserId.Should().Be(userId);
        alert.AcknowledgedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_AlreadyAcknowledged_ThrowsDomainException()
    {

        var alertId = Guid.NewGuid();
        var alert = new Alert { Id = alertId, IsAcknowledged = true, Title = "Test", Message = "Test", ServerId = Guid.NewGuid(), TriggeredAt = DateTime.UtcNow, CreatedAt = DateTime.UtcNow };
        var alerts = new List<Alert> { alert }.AsQueryable();
        var alertSet = CreateMockDbSet(alerts);
        _contextMock.Setup(c => c.Alerts).Returns(alertSet.Object);

        await Assert.ThrowsAsync<DomainException>(
            () => _handler.Handle(new AcknowledgeAlertCommand(alertId, Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_AlertNotFound_ThrowsNotFoundException()
    {

        var alerts = new List<Alert>().AsQueryable();
        var alertSet = CreateMockDbSet(alerts);
        _contextMock.Setup(c => c.Alerts).Returns(alertSet.Object);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _handler.Handle(new AcknowledgeAlertCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None));
    }

    private static Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
    {
        var mockSet = new Mock<DbSet<T>>();
        mockSet.As<IAsyncEnumerable<T>>().Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>())).Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(new TestAsyncQueryProvider<T>(data.Provider));
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
        return mockSet;
    }
}
