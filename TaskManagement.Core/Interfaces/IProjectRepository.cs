using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface IProjectRepository : IRepository<Project>
{
    Task<PagedResultDto<Project>> GetPagedAsync(QueryParametersDto parameters);
}