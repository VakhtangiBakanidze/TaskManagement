using AutoMapper;
using Moq;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Core.Mappings;
using TaskManagement.Core.Services;
using Xunit;
using Microsoft.Extensions.Logging;

namespace TaskManagement.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepo;
    private readonly IMapper _mapper;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _mockRepo = new Mock<IUserRepository>();
        var loggerFactory = LoggerFactory.Create(b => b.AddConsole());
        var config = new MapperConfigurationExpression();
        config.AddProfile<MappingProfile>();
        var mapperConfig = new MapperConfiguration(config, loggerFactory);
        _mapper = mapperConfig.CreateMapper();
        _service = new UserService(_mockRepo.Object, _mapper);
    }
    // GET BY ID
    [Fact]
    public async Task GetByIdAsync_ExistingUser_ReturnsUserDto()
    {
        var user = new User { Id = 1, FirstName = "ვახტანგი", LastName = "ბაქანიძე", Email = "vakhtangi@test.com" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(user);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal(user.FirstName, result.FirstName);
        Assert.Equal(user.Email, result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingUser_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
    }

    // CREATE
    [Fact]
    public async Task CreateAsync_ValidData_ReturnsCreatedUserDto()
    {
        var dto = new CreateUserDto
        {
            FirstName = "ვახტანგი",
            LastName = "ბაქანიძე",
            Email = "vakhtangi@test.com"
        };

        var user = new User { Id = 1, FirstName = dto.FirstName, LastName = dto.LastName, Email = dto.Email };
        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<User>())).ReturnsAsync(user);

        var result = await _service.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(dto.FirstName, result.FirstName);
        Assert.Equal(dto.Email, result.Email);
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Once);
    }

    // UPDATE
    [Fact]
    public async Task UpdateAsync_ExistingUser_ReturnsUpdatedUserDto()
    {
        var user = new User { Id = 1, FirstName = "ვახტანგი", LastName = "ბაქანიძე", Email = "vakhtangi@test.com" };
        var dto = new UpdateUserDto { FirstName = "დავით", LastName = "კაციტაძე", Email = "davit@test.com" };

        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(user);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<User>())).ReturnsAsync(user);

        var result = await _service.UpdateAsync(1, dto);

        Assert.NotNull(result);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingUser_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

        var result = await _service.UpdateAsync(99, new UpdateUserDto());

        Assert.Null(result);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
    }

    // DELETE
    [Fact]
    public async Task DeleteAsync_ExistingUser_ReturnsTrue()
    {
        var user = new User { Id = 1, FirstName = "ვახტანგი", LastName = "ბაქანიძე", Email = "vakhtangi@test.com" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(user);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingUser_ReturnsFalse()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

        var result = await _service.DeleteAsync(99);

        Assert.False(result);
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<User>()), Times.Never);
    }
}