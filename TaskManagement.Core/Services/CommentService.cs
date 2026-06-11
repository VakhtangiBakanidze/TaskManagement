using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Core.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IMapper _mapper;

    public CommentService(ICommentRepository commentRepository, IMapper mapper)
    {
        _commentRepository = commentRepository;
        _mapper = mapper;
    }

    public async Task<CommentDto?> GetByIdAsync(int id)
    {
        var comment = await _commentRepository.GetByIdAsync(id);
        return comment == null ? null : _mapper.Map<CommentDto>(comment);
    }

    public async Task<PagedResultDto<CommentDto>> GetAllAsync(QueryParametersDto parameters)
    {
        var pagedComments = await _commentRepository.GetPagedAsync(parameters);
        return new PagedResultDto<CommentDto>
        {
            Items = _mapper.Map<List<CommentDto>>(pagedComments.Items),
            TotalCount = pagedComments.TotalCount,
            PageNumber = pagedComments.PageNumber,
            PageSize = pagedComments.PageSize
        };
    }

    public async Task<CommentDto> CreateAsync(CreateCommentDto dto)
    {
        var comment = _mapper.Map<Comment>(dto);
        var created = await _commentRepository.CreateAsync(comment);
        return _mapper.Map<CommentDto>(created);
    }

    public async Task<CommentDto?> UpdateAsync(int id, UpdateCommentDto dto)
    {
        var comment = await _commentRepository.GetByIdAsync(id);
        if (comment == null) return null;

        _mapper.Map(dto, comment);
        var updated = await _commentRepository.UpdateAsync(comment);
        return _mapper.Map<CommentDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var comment = await _commentRepository.GetByIdAsync(id);
        if (comment == null) return false;

        await _commentRepository.DeleteAsync(comment);
        return true;
    }
}