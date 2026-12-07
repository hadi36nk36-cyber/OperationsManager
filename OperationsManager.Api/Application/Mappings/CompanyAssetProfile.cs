using AutoMapper;
using OperationsManager.Api.Application.DTOs.CompanyAsset;
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Mappings;

public class CompanyAssetProfile : Profile
{
    public CompanyAssetProfile()
    {
        CreateMap<CompanyAsset, CompanyAssetDto>();
    }
}