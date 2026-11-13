using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Models.Models;
using BuurtLab.Web.Data.Interfaces;

using BuurtLab.Web.Data.Interfaces;

namespace BuurtLab.Web.Business.Services
{
    public class BorrowerService : IBorrowerService
    {
        private readonly IBorrowerRepository _repository;
        private readonly BorrowerMapper _mapper;

        public BorrowerService(IBorrowerRepository repository, BorrowerMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public BorrowerModel? GetById(int id)
        {
            var borrower = _repository.GetById(id);
            if (borrower == null)
            {
                return null;
            }
            return _mapper.ToModel(borrower);
        }

        public IReadOnlyList<BorrowerModel> GetAll()
        {
            var borrowers = _repository.GetAll();
            return borrowers.Select(_mapper.ToModel).ToList();
        }

        public IReadOnlyList<BorrowerModel> GetBorrowerSelectList()
        {
            return GetAll();
        }

        public BorrowerModel Add(BorrowerModel borrower)
        {
            var borrowerEntity = _mapper.ToEntity(borrower);
            var createdBorrower = _repository.Add(borrowerEntity);
            return _mapper.ToModel(createdBorrower);
        }

        public BorrowerModel Update(BorrowerModel borrower)
        {
            var borrowerEntity = _mapper.ToEntity(borrower);
            var updatedBorrower = _repository.Update(borrowerEntity);
            return _mapper.ToModel(updatedBorrower);
        }

        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }
    }
}

