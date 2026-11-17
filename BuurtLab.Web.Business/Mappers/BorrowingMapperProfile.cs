using AutoMapper;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Mappers;

public class BorrowingMapperProfile : Profile
{
    public BorrowingMapperProfile()
    {
        CreateMap<BorrowingsEntity, BorrowingModel>()
            .ForMember(dest => dest.Id, x => x.MapFrom(src => src.Id))
            .ForMember(dest => dest.BorrowerId, x => x.MapFrom(src => src.BorrowerId))
            .ForMember(dest => dest.LoanDurationDays, x => x.MapFrom(src => src.LoanDurationDays))
            .ForMember(dest => dest.DueDate, x => x.MapFrom(src => src.DueDate))
            .ForMember(dest => dest.BorrowedAt, x => x.MapFrom(src => src.BorrowedAt))
            .ForMember(dest => dest.ReturnedAt, x => x.MapFrom(src => src.ReturnedAt));

        CreateMap<BorrowingModel, BorrowingsEntity>()
            .ForMember(dest => dest.Id, x => x.MapFrom(src => src.Id))
            .ForMember(dest => dest.BorrowerId, x => x.MapFrom(src => src.BorrowerId))
            .ForMember(dest => dest.LoanDurationDays, x => x.MapFrom(src => src.LoanDurationDays))
            .ForMember(dest => dest.DueDate, x => x.MapFrom(src => src.DueDate))
            .ForMember(dest => dest.BorrowedAt, x => x.MapFrom(src => src.BorrowedAt))
            .ForMember(dest => dest.ReturnedAt, x => x.MapFrom(src => src.ReturnedAt));
    }
}
