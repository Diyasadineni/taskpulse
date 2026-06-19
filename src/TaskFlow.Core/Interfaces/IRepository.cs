using TaskFlow.Core.Entities;

namespace TaskFlow.Core.Interfaces;

// Generic repository — OOP pattern shown clearly
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}

public interface ITaskRepository : IRepository<TaskItem>
{
    Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId);
    Task<IEnumerable<TaskItem>> GetByAssigneeIdAsync(int userId);
    Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskState status);
    Task<TaskItem?> GetBySalesforceIdAsync(string sfRecordId);
}

public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Project>> GetByOwnerIdAsync(int ownerId);
    Task<Project?> GetWithTasksAsync(int projectId);
}

public interface IUserRepository : IRepository<AppUser>
{
    Task<AppUser?> GetByEmailAsync(string email);
}
