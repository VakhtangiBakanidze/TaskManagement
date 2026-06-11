using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Core.Services;

public class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IMapper _mapper;

    public TaskItemService(ITaskItemRepository taskItemRepository, IMapper mapper)
    {
        _taskItemRepository = taskItemRepository;
        _mapper = mapper;
    }

    public async Task<TaskItemDto?> GetByIdAsync(int id)
    {
        var task = await _taskItemRepository.GetByIdAsync(id);
        return task == null ? null : _mapper.Map<TaskItemDto>(task);
    }

    public async Task<PagedResultDto<TaskItemDto>> GetAllAsync(QueryParametersDto parameters)
    {
        var pagedTasks = await _taskItemRepository.GetPagedAsync(parameters);
        return new PagedResultDto<TaskItemDto>
        {
            Items = _mapper.Map<List<TaskItemDto>>(pagedTasks.Items),
            TotalCount = pagedTasks.TotalCount,
            PageNumber = pagedTasks.PageNumber,
            PageSize = pagedTasks.PageSize
        };
    }

    public async Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto)
    {
        var task = _mapper.Map<TaskItem>(dto);
        var created = await _taskItemRepository.CreateAsync(task);
        return _mapper.Map<TaskItemDto>(created);
    }

    public async Task<TaskItemDto?> UpdateAsync(int id, UpdateTaskItemDto dto)
    {
        var task = await _taskItemRepository.GetByIdAsync(id);
        if (task == null) return null;

        _mapper.Map(dto, task);
        var updated = await _taskItemRepository.UpdateAsync(task);
        return _mapper.Map<TaskItemDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _taskItemRepository.GetByIdAsync(id);
        if (task == null) return false;

        await _taskItemRepository.DeleteAsync(task);
        return true;
    }
}