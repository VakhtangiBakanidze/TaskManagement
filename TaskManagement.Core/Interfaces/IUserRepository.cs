using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<PagedResultDto<User>> GetPagedAsync(QueryParametersDto parameters);
    Task<bool> EmailExistsAsync(string email);
}