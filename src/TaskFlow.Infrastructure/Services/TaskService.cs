using TaskFlow.Core.DTOs;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Interfaces;

namespace TaskFlow.Infrastructure.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskResponse>> GetByProjectAsync(int projectId);
    Task<TaskResponse?> GetByIdAsync(int id);
    Task<TaskResponse?> GetBySalesforceIdAsync(string sfId);
    Task<TaskResponse> CreateAsync(CreateTaskRequest request);
    Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request);
    Task<bool> DeleteAsync(int id);
}

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepo;

    public TaskService(ITaskRepository taskRepo) => _taskRepo = taskRepo;

    public async Task<IEnumerable<TaskResponse>> GetByProjectAsync(int projectId)
    {
        var tasks = await _taskRepo.GetByProjectIdAsync(projectId);
        return tasks.Select(MapToResponse);
    }

    public async Task<TaskResponse?> GetByIdAsync(int id)
    {
        var task = await _taskRepo.GetByIdAsync(id);
        return task is null ? null : MapToResponse(task);
    }

    public async Task<TaskResponse?> GetBySalesforceIdAsync(string sfId)
    {
        var task = await _taskRepo.GetBySalesforceIdAsync(sfId);
        return task is null ? null : MapToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = Enum.Parse<TaskPriority>(request.Priority, true),
            DueDate = request.DueDate,
            ProjectId = request.ProjectId,
            AssigneeId = request.AssigneeId,
            SalesforceRecordId = request.SalesforceRecordId
        };

        var created = await _taskRepo.AddAsync(task);
        // Reload with navigation properties
        var full = await _taskRepo.GetByIdAsync(created.Id);
        return MapToResponse(full!);
    }

    public async Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request)
    {
        var task = await _taskRepo.GetByIdAsync(id);
        if (task is null) return null;

        if (request.Title is not null) task.Title = request.Title;
        if (request.Description is not null) task.Description = request.Description;
        if (request.Status is not null) task.Status = Enum.Parse<TaskState>(request.Status, true);
        if (request.Priority is not null) task.Priority = Enum.Parse<TaskPriority>(request.Priority, true);
        if (request.DueDate is not null) task.DueDate = request.DueDate;
        if (request.AssigneeId is not null) task.AssigneeId = request.AssigneeId;
        task.UpdatedAt = DateTime.UtcNow;

        await _taskRepo.UpdateAsync(task);
        return MapToResponse(task);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _taskRepo.GetByIdAsync(id);
        if (task is null) return false;
        await _taskRepo.DeleteAsync(task);
        return true;
    }

    private static TaskResponse MapToResponse(TaskItem t) => new(
        t.Id, t.Title, t.Description,
        t.Status.ToString(), t.Priority.ToString(),
        t.DueDate, t.CreatedAt, t.UpdatedAt,
        t.ProjectId, t.Project?.Name ?? "",
        t.AssigneeId, t.Assignee?.FullName,
        t.SalesforceRecordId);
}
