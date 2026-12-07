using AutoMapper;
using OperationsManager.Api.Application.DTOs.Department;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Mappings;

public class DepartmentProfile : Profile
{
    public DepartmentProfile()
    {
        CreateMap<Department, DepartmentDto>();
    }
}