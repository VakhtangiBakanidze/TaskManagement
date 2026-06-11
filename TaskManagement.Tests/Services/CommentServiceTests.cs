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

public class CommentServiceTests
{
    private readonly Mock<ICommentRepository> _mockRepo;
    private readonly IMapper _mapper;
    private readonly CommentService _service;

    public CommentServiceTests()
    {
        _mockRepo = new Mock<ICommentRepository>();
        var loggerFactory = LoggerFactory.Create(b => b.AddConsole());
        var config = new MapperConfigurationExpression();
        config.AddProfile<MappingProfile>();
        var mapperConfig = new MapperConfiguration(config, loggerFactory);
        _mapper = mapperConfig.CreateMapper();
        _service = new CommentService(_mockRepo.Object, _mapper);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingComment_ReturnsCommentDto()
    {
        var comment = new Comment { Id = 1, Content = "კომენტარი", TaskId = 1 };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(comment);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(comment.Id, result.Id);
        Assert.Equal(comment.Content, result.Content);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingComment_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Comment?)null);

        var result = await _service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidData_ReturnsCreatedCommentDto()
    {
        var dto = new CreateCommentDto { Content = "კომენტარი", TaskId = 1 };
        var comment = new Comment { Id = 1, Content = dto.Content, TaskId = dto.TaskId };

        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Comment>())).ReturnsAsync(comment);

        var result = await _service.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(dto.Content, result.Content);
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<Comment>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ExistingComment_ReturnsUpdatedCommentDto()
    {
        var comment = new Comment { Id = 1, Content = "კომენტარი", TaskId = 1 };
        var dto = new UpdateCommentDto { Content = "განახლებული კომენტარი" };

        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(comment);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Comment>())).ReturnsAsync(comment);

        var result = await _service.UpdateAsync(1, dto);

        Assert.NotNull(result);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Comment>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingComment_ReturnsNull()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Comment?)null);

        var result = await _service.UpdateAsync(99, new UpdateCommentDto());

        Assert.Null(result);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Comment>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingComment_ReturnsTrue()
    {
        var comment = new Comment { Id = 1, Content = "კომენტარი", TaskId = 1 };
        _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(comment);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Comment>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingComment_ReturnsFalse()
    {
        _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Comment?)null);

        var result = await _service.DeleteAsync(99);

        Assert.False(result);
        _mockRepo.Verify(r => r.DeleteAsync(It.IsAny<Comment>()), Times.Never);
    }
}