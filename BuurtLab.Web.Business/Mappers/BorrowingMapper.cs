using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Mappers;

public sealed class BorrowingMapper
{
    public BorrowingModel ToModel(BorrowingsEntity entity)
    {
        if (entity == null) return null;

        return new BorrowingModel
        {
            Id = entity.Id,
            BorrowerId = entity.BorrowerId,
            LoanDurationDays = entity.LoanDurationDays,
            DueDate = entity.DueDate,
            BorrowedAt = entity.BorrowedAt,
            ReturnedAt = entity.ReturnedAt
        };
    }

    public BorrowingsEntity ToEntity(BorrowingModel model)
    {
        if (model == null) return null;

        return new BorrowingsEntity
        {
            Id = model.Id,
            BorrowerId = model.BorrowerId,
            LoanDurationDays = model.LoanDurationDays,
            DueDate = model.DueDate,
            BorrowedAt = model.BorrowedAt,
            ReturnedAt = model.ReturnedAt
        };
    }

    public void UpdateEntity(BorrowingsEntity entity, BorrowingModel model)
    {
        if (entity == null || model == null) return;

        entity.BorrowerId = model.BorrowerId;
        entity.LoanDurationDays = model.LoanDurationDays;
        entity.DueDate = model.DueDate;
        entity.BorrowedAt = model.BorrowedAt;
        entity.ReturnedAt = model.ReturnedAt;
    }
}