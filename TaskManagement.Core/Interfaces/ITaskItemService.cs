using System.Threading.Tasks;
using TaskManagement.Core.DTOs;

namespace TaskManagement.Core.Interfaces;

public interface ITaskItemService
{
    Task<TaskItemDto?> GetByIdAsync(int id);
    Task<PagedResultDto<TaskItemDto>> GetAllAsync(QueryParametersDto parameters);
    Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto);
    Task<TaskItemDto?> UpdateAsync(int id, UpdateTaskItemDto dto);
    Task<bool> DeleteAsync(int id);
}