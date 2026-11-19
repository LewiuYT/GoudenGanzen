using AutoMapper;
using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Data.Interfaces;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Services;

public class BorrowingService : IBorrowingService
{
    private readonly IBorrowingRepository _repository;
    private readonly IMapper _mapper;

    public BorrowingService(
        IBorrowingRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public BorrowingModel? GetById(int id)
    {
        var borrowing = _repository.GetById(id);

        if (borrowing == null)
        {
            return null;
        }

        return _mapper.Map<BorrowingModel>(borrowing);
    }

    public IList<BorrowingModel> GetAll()
    {
        var borrowings = _repository.GetAll();
        return borrowings.Select(_mapper.Map<BorrowingModel>).ToList();
    }

    public BorrowingModel Create(BorrowingModel borrowing)
    {
        var borrowingEntity = _mapper.Map<BorrowingEntity>(borrowing);
        var createdBorrowing = _repository.Create(borrowingEntity);

        return _mapper.Map<BorrowingModel>(createdBorrowing);
    }

    public BorrowingModel Update(BorrowingModel borrowing)
    {
        var borrowingEntity = _mapper.Map<BorrowingEntity>(borrowing);
        var updatedBorrowing = _repository.Update(borrowingEntity);

        return _mapper.Map<BorrowingModel>(updatedBorrowing);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}