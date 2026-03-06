using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repo;

    public TaskService(ITaskRepository repo) => _repo = repo;

    public async Task<ApiResponse<TaskResponseDto>> CreateTaskAsync(CreateTaskDto dto, string userId)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            OwnerUserId = userId,
            CreatedAt = DateTime.UtcNow,
            IsCompleted = false
        };

        var created = await _repo.CreateAsync(task);
        return ApiResponse<TaskResponseDto>.Ok(MapToDto(created), "Task created.");
    }

    public async Task<ApiResponse<TaskResponseDto>> UpdateTaskAsync(int id, UpdateTaskDto dto, string userId)
    {
        var task = await _repo.GetByIdAsync(id);
        if (task == null)
            return ApiResponse<TaskResponseDto>.Fail("Task not found.");
        if (task.OwnerUserId != userId)
            return ApiResponse<TaskResponseDto>.Fail("Access denied.");

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.DueDate = dto.DueDate;

        var updated = await _repo.UpdateAsync(task);
        return ApiResponse<TaskResponseDto>.Ok(MapToDto(updated));
    }

    public async Task<ApiResponse<List<TaskResponseDto>>> GetTasksAsync(string userId, bool isAdmin)
    {
        var tasks = isAdmin
            ? await _repo.GetAllAsync()
            : await _repo.GetByOwnerAsync(userId);

        return ApiResponse<List<TaskResponseDto>>.Ok(tasks.Select(MapToDto).ToList());
    }

    public async Task<ApiResponse<TaskResponseDto>> MarkCompletedAsync(int id)
    {
        var task = await _repo.GetByIdAsync(id);
        if (task == null)
            return ApiResponse<TaskResponseDto>.Fail("Task not found.");

        task.IsCompleted = true;
        var updated = await _repo.UpdateAsync(task);
        return ApiResponse<TaskResponseDto>.Ok(MapToDto(updated), "Task marked as completed.");
    }

    public async Task<ApiResponse<string>> DeleteTaskAsync(int id, string userId)
    {
        var task = await _repo.GetByIdAsync(id);
        if (task == null)
            return ApiResponse<string>.Fail("Task not found.");

        if (task.OwnerUserId != userId)
            return ApiResponse<string>.Fail("Access denied.");

        if (task.IsCompleted)
            return ApiResponse<string>.Fail("Cannot delete completed tasks.");

        await _repo.DeleteAsync(task);
        return ApiResponse<string>.Ok("Task deleted successfully.", "Task deleted successfully.");
    }

    private static TaskResponseDto MapToDto(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        IsCompleted = t.IsCompleted,
        CreatedAt = t.CreatedAt,
        DueDate = t.DueDate,
        OwnerUserId = t.OwnerUserId
    };
}
