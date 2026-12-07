using AutoMapper;
using OperationsManager.Api.Application.DTOs.MeetingAttendee;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Mappings;

public class MeetingAttendeeProfile : Profile
{
    public MeetingAttendeeProfile()
    {
        CreateMap<MeetingAttendee, MeetingAttendeeDto>()
    .ForMember(
        dest => dest.AttendeeStatus,
        opt => opt.MapFrom(src => (int)src.Status));
    }
}