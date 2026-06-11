using Application.Common.Interfaces;
using Application.Features.Auth.Commands;
using Application.Features.Auth.Handlers;
using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace UnitTests.Features.Auth;

public class LoginHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly LoginHandler _handler;

    public LoginHandlerTests()
    {
        _contextMock    = new Mock<IApplicationDbContext>();
        _jwtServiceMock = new Mock<IJwtService>();
        _handler        = new LoginHandler(_contextMock.Object, _jwtServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsLoginResponse()
    {
        var password     = "Test@123";
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
        var userId       = Guid.NewGuid();
        var roleId       = Guid.NewGuid();

        var user = new User
        {
            Id           = userId,
            Username     = "testuser",
            Email        = "test@test.com",
            PasswordHash = passwordHash,
            IsActive     = true,
        };

        var userRole = new UserRole { UserId = userId, RoleId = roleId, AssignedAt = DateTime.UtcNow };
        var role     = new Role    { Id = roleId, Name = "User" };

        var usersMock = CreateMockDbSet(new List<User> { user }.AsQueryable());
        _contextMock.Setup(c => c.Users).Returns(usersMock.Object);

        var userRolesMock = CreateMockDbSet(new List<UserRole> { userRole }.AsQueryable());
        _contextMock.Setup(c => c.UserRoles).Returns(userRolesMock.Object);

        var rolesMock = CreateMockDbSet(new List<Role> { role }.AsQueryable());
        _contextMock.Setup(c => c.Roles).Returns(rolesMock.Object);

        var refreshMock = CreateMockDbSet(new List<RefreshToken>().AsQueryable());
        _contextMock.Setup(c => c.RefreshTokens).Returns(refreshMock.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _jwtServiceMock.Setup(j => j.GenerateAccessToken(user, It.IsAny<IEnumerable<string>>())).Returns("access-token");
        _jwtServiceMock.Setup(j => j.GenerateRefreshToken()).Returns("refresh-token");

        var command = new LoginCommand("test@test.com", password);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.AccessToken.Should().Be("access-token");
        result.RefreshToken.Should().Be("refresh-token");
        result.Email.Should().Be("test@test.com");
        result.Roles.Should().Contain("User");
    }

    [Fact]
    public async Task Handle_InvalidPassword_ThrowsUnauthorizedException()
    {
        var user = new User
        {
            Id           = Guid.NewGuid(),
            Email        = "test@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct-password"),
            IsActive     = true,
        };

        var mockSet = CreateMockDbSet(new List<User> { user }.AsQueryable());
        _contextMock.Setup(c => c.Users).Returns(mockSet.Object);

        var command = new LoginCommand("test@test.com", "wrong-password");

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_NonExistentEmail_ThrowsUnauthorizedException()
    {
        var mockSet = CreateMockDbSet(new List<User>().AsQueryable());
        _contextMock.Setup(c => c.Users).Returns(mockSet.Object);

        var command = new LoginCommand("notfound@test.com", "password");

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => _handler.Handle(command, CancellationToken.None));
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
