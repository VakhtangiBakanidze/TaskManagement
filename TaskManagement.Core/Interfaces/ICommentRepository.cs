using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface ICommentRepository : IRepository<Comment>
{
    Task<PagedResultDto<Comment>> GetPagedAsync(QueryParametersDto parameters);
    Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId);
}