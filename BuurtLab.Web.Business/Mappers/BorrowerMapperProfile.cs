using AutoMapper;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Mappers;

public sealed class BorrowerMapperProfile : Profile
{
    public BorrowerMapperProfile() {
        CreateMap<BorrowerEntity, BorrowerModel>()
            .ForMember(dest => dest.Id, x => x.MapFrom(src => src.Id))
            .ForMember(dest => dest.FirstName, x => x.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, x => x.MapFrom(src => src.LastName))
            .ForMember(dest => dest.PhoneNumber, x => x.MapFrom(src => src.PhoneNumber))
            .ForMember(dest => dest.Email, x => x.MapFrom(src => src.Email))
            .ForMember(dest => dest.Street, x => x.MapFrom(src => src.Street))
            .ForMember(dest => dest.City, x => x.MapFrom(src => src.City))
            .ForMember(dest => dest.PostalCode, x => x.MapFrom(src => src.PostalCode));
            
       CreateMap<BorrowerModel, BorrowerEntity>()
            .ForMember(dest => dest.Id, x => x.MapFrom(src => src.Id))
            .ForMember(dest => dest.FirstName, x => x.MapFrom(src => src.FirstName))
            .ForMember(dest => dest.LastName, x => x.MapFrom(src => src.LastName))
            .ForMember(dest => dest.PhoneNumber, x => x.MapFrom(src => src.PhoneNumber))
            .ForMember(dest => dest.Email, x => x.MapFrom(src => src.Email))
            .ForMember(dest => dest.Street, x => x.MapFrom(src => src.Street))
            .ForMember(dest => dest.City, x => x.MapFrom(src => src.City))
            .ForMember(dest => dest.PostalCode, x => x.MapFrom(src => src.PostalCode))
            
            .ForMember(dest => dest.Borrowings, x => x.Ignore());
    }
}
