using AutoMapper;
using OperationsManager.Api.Application.DTOs.Announcement;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Mappings;

public class AnnouncementProfile : Profile
{
    public AnnouncementProfile()
    {
        CreateMap<Announcement, AnnouncementDto>();
    }
}