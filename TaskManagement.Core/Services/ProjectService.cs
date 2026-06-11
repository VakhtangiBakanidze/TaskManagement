using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Core.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;

    public ProjectService(IProjectRepository projectRepository, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
    }

    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        return project == null ? null : _mapper.Map<ProjectDto>(project);
    }

    public async Task<PagedResultDto<ProjectDto>> GetAllAsync(QueryParametersDto parameters)
    {
        var pagedProjects = await _projectRepository.GetPagedAsync(parameters);
        return new PagedResultDto<ProjectDto>
        {
            Items = _mapper.Map<List<ProjectDto>>(pagedProjects.Items),
            TotalCount = pagedProjects.TotalCount,
            PageNumber = pagedProjects.PageNumber,
            PageSize = pagedProjects.PageSize
        };
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
    {
        var project = _mapper.Map<Project>(dto);
        var created = await _projectRepository.CreateAsync(project);
        return _mapper.Map<ProjectDto>(created);
    }

    public async Task<ProjectDto?> UpdateAsync(int id, UpdateProjectDto dto)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null) return null;

        _mapper.Map(dto, project);
        var updated = await _projectRepository.UpdateAsync(project);
        return _mapper.Map<ProjectDto>(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null) return false;

        await _projectRepository.DeleteAsync(project);
        return true;
    }
}