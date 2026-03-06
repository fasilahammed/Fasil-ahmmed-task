using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs;

namespace TaskManagement.Application.Interfaces;

public interface ITaskService
{
    Task<ApiResponse<TaskResponseDto>> CreateTaskAsync(CreateTaskDto dto, string userId);
    Task<ApiResponse<TaskResponseDto>> UpdateTaskAsync(int id, UpdateTaskDto dto, string userId);
    Task<ApiResponse<List<TaskResponseDto>>> GetTasksAsync(string userId, bool isAdmin);
    Task<ApiResponse<TaskResponseDto>> MarkCompletedAsync(int id);
    Task<ApiResponse<string>> DeleteTaskAsync(int id, string userId);
}
