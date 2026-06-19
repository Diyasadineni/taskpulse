namespace TaskFlow.Core.DTOs;

// ── Auth ────────────────────────────────────────────────
public record LoginRequest(string Email, string Password);
public record RegisterRequest(string FullName, string Email, string Password);
public record AuthResponse(string Token, string Email, string Role, DateTime Expires);

// ── Task ────────────────────────────────────────────────
public record CreateTaskRequest(
    string Title,
    string Description,
    string Priority,
    DateTime? DueDate,
    int ProjectId,
    int? AssigneeId,
    string? SalesforceRecordId);

public record UpdateTaskRequest(
    string? Title,
    string? Description,
    string? Status,
    string? Priority,
    DateTime? DueDate,
    int? AssigneeId);

public record TaskResponse(
    int Id,
    string Title,
    string Description,
    string Status,
    string Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int ProjectId,
    string ProjectName,
    int? AssigneeId,
    string? AssigneeName,
    string? SalesforceRecordId);

// ── Project ─────────────────────────────────────────────
public record CreateProjectRequest(string Name, string Description);
public record UpdateProjectRequest(string? Name, string? Description);

public record ProjectResponse(
    int Id,
    string Name,
    string Description,
    DateTime CreatedAt,
    int OwnerId,
    string OwnerName,
    int TaskCount);

// ── User ────────────────────────────────────────────────
public record UserResponse(int Id, string FullName, string Email, string Role, DateTime CreatedAt);
