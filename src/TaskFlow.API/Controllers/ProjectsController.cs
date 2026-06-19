using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Core.DTOs;
using TaskFlow.Core.Entities;
using TaskFlow.Core.Interfaces;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectRepository _projectRepo;
    public ProjectsController(IProjectRepository projectRepo) => _projectRepo = projectRepo;

    /// <summary>Get all projects</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProjectResponse>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _projectRepo.GetAllAsync();
        var response = projects.Select(p => new ProjectResponse(
            p.Id, p.Name, p.Description, p.CreatedAt,
            p.OwnerId, p.Owner?.FullName ?? "",
            p.Tasks?.Count ?? 0));
        return Ok(response);
    }

    /// <summary>Get a project with its tasks</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProjectResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _projectRepo.GetWithTasksAsync(id);
        if (project is null) return NotFound();

        return Ok(new ProjectResponse(
            project.Id, project.Name, project.Description, project.CreatedAt,
            project.OwnerId, project.Owner?.FullName ?? "",
            project.Tasks.Count));
    }

    /// <summary>Create a new project</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProjectResponse), 201)]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
    {
        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            OwnerId = userId
        };

        var created = await _projectRepo.AddAsync(project);
        var response = new ProjectResponse(
            created.Id, created.Name, created.Description,
            created.CreatedAt, created.OwnerId, "", 0);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, response);
    }

    /// <summary>Update a project</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProjectResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectRequest request)
    {
        var project = await _projectRepo.GetByIdAsync(id);
        if (project is null) return NotFound();

        if (request.Name is not null) project.Name = request.Name;
        if (request.Description is not null) project.Description = request.Description;
        await _projectRepo.UpdateAsync(project);

        return Ok(new ProjectResponse(
            project.Id, project.Name, project.Description,
            project.CreatedAt, project.OwnerId, "", 0));
    }

    /// <summary>Delete a project (Admin only)</summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _projectRepo.GetByIdAsync(id);
        if (project is null) return NotFound();
        await _projectRepo.DeleteAsync(project);
        return NoContent();
    }
}
