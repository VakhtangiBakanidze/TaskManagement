using TaskManagement.Core.Entities;

namespace TaskManagement.Core.DTOs;

public class TaskItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Entities.TaskStatus Status { get; set; }
    public int ProjectId { get; set; }
    public int AssignedUserId { get; set; }
}

public class CreateTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public int AssignedUserId { get; set; }
}

public class UpdateTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Entities.TaskStatus Status { get; set; }
    public int ProjectId { get; set; }
    public int AssignedUserId { get; set; }
}