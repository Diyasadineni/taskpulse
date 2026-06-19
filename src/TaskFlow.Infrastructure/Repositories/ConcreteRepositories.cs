using Microsoft.EntityFrameworkCore;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Interfaces;
using TaskFlow.Infrastructure.Data;

namespace TaskFlow.Infrastructure.Repositories;

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(TaskFlowDbContext context) : base(context) { }

    public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId) =>
        await _context.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Project)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();

    public async Task<IEnumerable<TaskItem>> GetByAssigneeIdAsync(int userId) =>
        await _context.Tasks
            .Include(t => t.Project)
            .Where(t => t.AssigneeId == userId)
            .ToListAsync();

    public async Task<IEnumerable<TaskItem>> GetByStatusAsync(TaskState status) =>
        await _context.Tasks
            .Include(t => t.Assignee)
            .Include(t => t.Project)
            .Where(t => t.Status == status)
            .ToListAsync();

    public async Task<TaskItem?> GetBySalesforceIdAsync(string sfRecordId) =>
        await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.SalesforceRecordId == sfRecordId);
}

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(TaskFlowDbContext context) : base(context) { }

    public async Task<IEnumerable<Project>> GetByOwnerIdAsync(int ownerId) =>
        await _context.Projects
            .Include(p => p.Owner)
            .Where(p => p.OwnerId == ownerId)
            .ToListAsync();

    public async Task<Project?> GetWithTasksAsync(int projectId) =>
        await _context.Projects
            .Include(p => p.Tasks)
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == projectId);
}

public class UserRepository : Repository<AppUser>, IUserRepository
{
    public UserRepository(TaskFlowDbContext context) : base(context) { }

    public async Task<AppUser?> GetByEmailAsync(string email) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());
}
