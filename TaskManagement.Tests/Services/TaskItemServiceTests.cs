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

public class TaskItemServiceTests
{
    private readonly Mock<ITaskItemRepository> _mockRepo;
    private readonly IMapper _mapper;
    private readonly TaskItemService _service;

    public TaskItemServiceTests()
    {
        _mockRepo = new Mock<ITaskItemRepository>();
        var loggerFactory = LoggerFactory.Create(b => b.AddConsole());
        var config = new MapperConfigurationExpression();
        config.AddProfile<MappingProfile>();
        var mapperConfig = new MapperConfiguration(config, loggerFactory);
        _mapper = mapperConfig.CreateMapper();
        _service = new TaskItemService(_mockRepo.Object, _mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingTask_ReturnsTaskItemDto()
    {
        var task = new TaskItem { Id = 1, Title = "ამოცანა 1", ProjectId = 1, AssignedUserId = 1 };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(task.Id, result.Id);
        Assert.Equal(task.Title, result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingTask_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidData_ReturnsCreatedTaskItemDto()
    {
        var dto = new CreateTaskItemDto { Title = "ამოცანა 1", ProjectId = 1, AssignedUserId = 1 };
        var task = new TaskItem { Id = 1, Title = dto.Title, ProjectId = dto.ProjectId, AssignedUserId = dto.AssignedUserId };

        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<TaskItem>())).ReturnsAsync(task);

        var result = await _service.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ExistingTask_ReturnsUpdatedTaskItemDto()
    {
        var task = new TaskItem { Id = 1, Title = "ამოცანა 1", ProjectId = 1, AssignedUserId = 1 };
        var dto = new UpdateTaskItemDto { Title = "განახლებული ამოცანა", ProjectId = 1, AssignedUserId = 1 };

        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync(task);

        var result = await _service.UpdateAsync(1, dto);

        Assert.NotNull(result);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingTask_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var result = await _service.UpdateAsync(99, new UpdateTaskItemDto());

        Assert.Null(result);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingTask_ReturnsTrue()
    {
        var task = new TaskItem { Id = 1, Title = "ამოცანა 1", ProjectId = 1, AssignedUserId = 1 };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingTask_ReturnsFalse()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var result = await _service.DeleteAsync(99);

        Assert.False(result);
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<TaskItem>()), Times.Never);
    }
}