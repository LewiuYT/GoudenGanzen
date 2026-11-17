using AutoMapper;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Mappers;

public sealed class MaterialMapperProfile : Profile {
    public MaterialMapperProfile() {
        CreateMap<MaterialEntity, MaterialModel>()
            .ForMember(dest => dest.Id, x => x.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, x => x.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, x => x.MapFrom(src => src.Description));

        CreateMap<MaterialModel, MaterialEntity>()
            .ForMember(dest => dest.Id, x => x.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, x => x.MapFrom(src => src.Name))
            .ForMember(dest => dest.Description, x => x.MapFrom(src => src.Description));
    }
}
