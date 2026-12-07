using AutoMapper;
using OperationsManager.Api.Application.DTOs.Employee;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Mappings;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeDto>()
            .ForMember(dest => dest.NationalCode, opt => opt.MapFrom(src => src.NationalCode.Value));
    }
}