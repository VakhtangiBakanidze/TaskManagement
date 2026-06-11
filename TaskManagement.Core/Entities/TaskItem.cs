using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagement.Core.Entities;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public int ProjectId { get; set; }
    public int AssignedUserId { get; set; }

    public Project Project { get; set; } = null!;
    public User AssignedUser { get; set; } = null!;
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}