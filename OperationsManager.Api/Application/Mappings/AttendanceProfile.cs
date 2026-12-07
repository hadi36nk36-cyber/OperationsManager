using AutoMapper;
using OperationsManager.Api.Application.DTOs.Attendance;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Mappings;

public class AttendanceProfile : Profile
{
    public AttendanceProfile()
    {
        CreateMap<Attendance, AttendanceDto>();
    }
}