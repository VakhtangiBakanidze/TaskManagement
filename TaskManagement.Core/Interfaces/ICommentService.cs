using System.Threading.Tasks;
using TaskManagement.Core.DTOs;

namespace TaskManagement.Core.Interfaces;

public interface ICommentService
{
    Task<CommentDto?> GetByIdAsync(int id);
    Task<PagedResultDto<CommentDto>> GetAllAsync(QueryParametersDto parameters);
    Task<CommentDto> CreateAsync(CreateCommentDto dto);
    Task<CommentDto?> UpdateAsync(int id, UpdateCommentDto dto);
    Task<bool> DeleteAsync(int id);
}