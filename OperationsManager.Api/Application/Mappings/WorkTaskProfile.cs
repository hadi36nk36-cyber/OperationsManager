using AutoMapper;
using OperationsManager.Api.Application.DTOs.WorkTask;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Mappings;

public class WorkTaskProfile : Profile
{
    public WorkTaskProfile()
    {
        CreateMap<WorkTask, WorkTaskDto>();
    }
}