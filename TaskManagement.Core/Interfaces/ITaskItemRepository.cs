using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface ITaskItemRepository : IRepository<TaskItem>
{
    Task<PagedResultDto<TaskItem>> GetPagedAsync(QueryParametersDto parameters);
    Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId);
    Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId);
}