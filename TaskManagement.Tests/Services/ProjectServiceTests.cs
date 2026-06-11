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

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _mockRepo;
    private readonly IMapper _mapper;
    private readonly ProjectService _service;

    public ProjectServiceTests()
    {
        _mockRepo = new Mock<IProjectRepository>();
        var loggerFactory = LoggerFactory.Create(b => b.AddConsole());
        var config = new MapperConfigurationExpression();
        config.AddProfile<MappingProfile>();
        var mapperConfig = new MapperConfiguration(config, loggerFactory);
        _mapper = mapperConfig.CreateMapper();
        _service = new ProjectService(_mockRepo.Object, _mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingProject_ReturnsProjectDto()
    {
        var project = new Project { Id = 1, Name = "პროექტი 1", Description = "აღწერა" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(project.Id, result.Id);
        Assert.Equal(project.Name, result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingProject_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Project?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidData_ReturnsCreatedProjectDto()
    {
        var dto = new CreateProjectDto { Name = "პროექტი 1", Description = "აღწერა" };
        var project = new Project { Id = 1, Name = dto.Name, Description = dto.Description };

        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Project>())).ReturnsAsync(project);

        var result = await _service.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(dto.Name, result.Name);
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<Project>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ExistingProject_ReturnsUpdatedProjectDto()
    {
        var project = new Project { Id = 1, Name = "პროექტი 1", Description = "აღწერა" };
        var dto = new UpdateProjectDto { Name = "განახლებული პროექტი", Description = "ახალი აღწერა" };

        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Project>())).ReturnsAsync(project);

        var result = await _service.UpdateAsync(1, dto);

        Assert.NotNull(result);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Project>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingProject_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Project?)null);

        var result = await _service.UpdateAsync(99, new UpdateProjectDto());

        Assert.Null(result);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Project>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingProject_ReturnsTrue()
    {
        var project = new Project { Id = 1, Name = "პროექტი 1", Description = "აღწერა" };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Project>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingProject_ReturnsFalse()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Project?)null);

        var result = await _service.DeleteAsync(99);

        Assert.False(result);
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Project>()), Times.Never);
    }
}