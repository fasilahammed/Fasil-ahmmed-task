using Moq;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Tests.Unit;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repoMock;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _repoMock = new Mock<ITaskRepository>();
        _service = new TaskService(_repoMock.Object);
    }

    [Fact]
    public async Task CreateTask_ShouldReturnSuccess_WithCorrectOwner()
    {
        var dto = new CreateTaskDto { Title = "Test Task" };
        var userId = "user-001";

        _repoMock.Setup(r => r.CreateAsync(It.IsAny<TaskItem>()))
                 .ReturnsAsync((TaskItem t) => t);

        var result = await _service.CreateTaskAsync(dto, userId);

        Assert.True(result.Success);
        Assert.Equal(userId, result.Data!.OwnerUserId);
        Assert.False(result.Data.IsCompleted);
    }

    [Fact]
    public async Task UpdateTask_ShouldFail_WhenUserIsNotOwner()
    {
        var task = new TaskItem { Id = 1, Title = "Old", OwnerUserId = "user-999" };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);

        var result = await _service.UpdateTaskAsync(1,
            new UpdateTaskDto { Title = "New" }, "user-001");

        Assert.False(result.Success);
        Assert.Equal("Access denied.", result.Message);
    }

    [Fact]
    public async Task MarkCompleted_ShouldFail_WhenTaskNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var result = await _service.MarkCompletedAsync(99);

        Assert.False(result.Success);
        Assert.Equal("Task not found.", result.Message);
    }
}
