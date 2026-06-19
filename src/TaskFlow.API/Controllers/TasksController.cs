using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Core.DTOs;
using TaskFlow.Infrastructure.Services;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    public TasksController(ITaskService taskService) => _taskService = taskService;

    /// <summary>Get all tasks for a project</summary>
    [HttpGet("project/{projectId}")]
    [ProducesResponseType(typeof(IEnumerable<TaskResponse>), 200)]
    public async Task<IActionResult> GetByProject(int projectId)
    {
        var tasks = await _taskService.GetByProjectAsync(projectId);
        return Ok(tasks);
    }

    /// <summary>Get a single task by ID</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>Look up a task by its Salesforce Record ID (e.g., 0015g00000XyzAB)</summary>
    [HttpGet("salesforce/{sfId}")]
    [ProducesResponseType(typeof(TaskResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetBySalesforceId(string sfId)
    {
        var task = await _taskService.GetBySalesforceIdAsync(sfId);
        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>Create a new task</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        var task = await _taskService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    /// <summary>Update a task (partial update supported)</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        var task = await _taskService.UpdateAsync(id, request);
        return task is null ? NotFound() : Ok(task);
    }

    /// <summary>Delete a task</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _taskService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
