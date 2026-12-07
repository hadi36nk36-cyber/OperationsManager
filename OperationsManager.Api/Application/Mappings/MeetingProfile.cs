using AutoMapper;
using OperationsManager.Api.Application.DTOs.Meeting;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Mappings;

public class MeetingProfile : Profile
{
    public MeetingProfile()
    {
        CreateMap<Meeting, MeetingDto>();
    }
}