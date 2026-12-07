using AutoMapper;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Application.DTOs.Position;

namespace OperationsManager.Api.Application.Mapping;

public class PositionMapping : Profile
{
    public PositionMapping()
    {
        CreateMap<Position, PositionDto>();
        CreateMap<PositionDto, Position>();
    }
}