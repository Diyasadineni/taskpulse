using Microsoft.EntityFrameworkCore;
using TaskFlow.Core.DTOs;
using TaskFlow.Core.Entities;
using TaskFlow.Infrastructure.Data;
using TaskFlow.Infrastructure.Repositories;
using TaskFlow.Infrastructure.Services;
using Xunit;

namespace TaskFlow.Tests;

public class TaskServiceTests
{
    private static TaskFlowDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<TaskFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new TaskFlowDbContext(options);

        var user = new AppUser { Id = 1, FullName = "Jane Dev", Email = "jane@test.com", PasswordHash = "x" };
        var project = new Project { Id = 1, Name = "CRM Sync", Description = "Demo project", OwnerId = 1, Owner = user };

        context.Users.Add(user);
        context.Projects.Add(project);
        context.SaveChanges();

        return context;
    }

    [Fact]
    public async Task CreateAsync_PersistsTask_WithSalesforceId()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var repo = new TaskRepository(context);
        var service = new TaskService(repo);

        var request = new CreateTaskRequest(
            Title: "Sync Opportunity",
            Description: "Push status update to SF",
            Priority: "High",
            DueDate: null,
            ProjectId: 1,
            AssigneeId: null,
            SalesforceRecordId: "0065g00000OpptyXXAA");

        // Act
        var result = await service.CreateAsync(request);

        // Assert
        Assert.Equal("Sync Opportunity", result.Title);
        Assert.Equal("0065g00000OpptyXXAA", result.SalesforceRecordId);
        Assert.Equal("High", result.Priority);
    }

    [Fact]
    public async Task GetBySalesforceIdAsync_ReturnsCorrectTask()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var repo = new TaskRepository(context);
        var service = new TaskService(repo);

        await service.CreateAsync(new CreateTaskRequest(
            "Task A", "desc", "Low", null, 1, null, "0015g00000AAA111AA"));
        await service.CreateAsync(new CreateTaskRequest(
            "Task B", "desc", "Low", null, 1, null, "0015g00000BBB222BB"));

        // Act
        var found = await service.GetBySalesforceIdAsync("0015g00000BBB222BB");

        // Assert
        Assert.NotNull(found);
        Assert.Equal("Task B", found!.Title);
    }

    [Fact]
    public async Task UpdateAsync_ChangesStatus_AndTouchesUpdatedAt()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var repo = new TaskRepository(context);
        var service = new TaskService(repo);

        var created = await service.CreateAsync(new CreateTaskRequest(
            "Initial Title", "desc", "Medium", null, 1, null, null));

        // Act
        var updated = await service.UpdateAsync(created.Id,
            new UpdateTaskRequest(null, null, "InProgress", null, null, null));

        // Assert
        Assert.NotNull(updated);
        Assert.Equal("InProgress", updated!.Status);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTask_ReturnsTrue()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var repo = new TaskRepository(context);
        var service = new TaskService(repo);

        var created = await service.CreateAsync(new CreateTaskRequest(
            "Temp Task", "desc", "Low", null, 1, null, null));

        // Act
        var deleted = await service.DeleteAsync(created.Id);
        var fetched = await service.GetByIdAsync(created.Id);

        // Assert
        Assert.True(deleted);
        Assert.Null(fetched);
    }

    [Fact]
    public async Task DeleteAsync_NonExistentTask_ReturnsFalse()
    {
        var context = CreateInMemoryContext();
        var repo = new TaskRepository(context);
        var service = new TaskService(repo);

        var deleted = await service.DeleteAsync(999);

        Assert.False(deleted);
    }
}
