using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Business.Services;

public class BorrowingService : IBorrowingService
{
    private readonly BorrowingRepository _repository;
    private readonly BorrowingMapper _mapper;

    public BorrowingService(
        BorrowingRepository repository,
        BorrowingMapper mapper)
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

        return _mapper.ToModel(borrowing);
    }

    public IList<BorrowingModel> GetAll()
    {
        var borrowings = _repository.GetAll();
        return borrowings.Select(_mapper.ToModel).ToList();
    }

    public BorrowingModel Create(BorrowingModel borrowing)
    {
        var borrowingEntity = _mapper.ToEntity(borrowing);
        var createdBorrowing = _repository.Create(borrowingEntity);

        return _mapper.ToModel(createdBorrowing);
    }

    public BorrowingModel Update(BorrowingModel borrowing)
    {
        var borrowingEntity = _mapper.ToEntity(borrowing);
        var updatedBorrowing = _repository.Update(borrowingEntity);

        return _mapper.ToModel(updatedBorrowing);
    }

    public bool Delete(int id)
    {
        return _repository.Delete(id);
    }
}