using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Models.Models;
using BuurtLab.Web.Data.Interfaces;

using BuurtLab.Web.Data.Interfaces;
using AutoMapper;
using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Business.Interfaces;

namespace BuurtLab.Web.Business.Services
{
    public class BorrowerService : IBorrowerService
    {
        private readonly IBorrowerRepository _repository;
        private readonly IMapper _mapper;

        public BorrowerService(IBorrowerRepository repository, IMapper mapper)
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
            return _mapper.Map<BorrowerModel>(borrower);
        }

        public IReadOnlyList<BorrowerModel> GetAll()
        {
            var borrowers = _repository.GetAll();
            return borrowers.Select(_mapper.Map<BorrowerModel>).ToList();
        }

        public IReadOnlyList<BorrowerModel> GetBorrowerSelectList()
        {
            return GetAll();
        }

        public BorrowerModel Add(BorrowerModel borrower)
        {
            var borrowerEntity = _mapper.Map<BorrowerEntity>(borrower);
            var createdBorrower = _repository.Add(borrowerEntity);
            return _mapper.Map<BorrowerModel>(createdBorrower);
        }

        public BorrowerModel Update(BorrowerModel borrower)
        {
            var borrowerEntity = _mapper.Map<BorrowerEntity>(borrower);
            var updatedBorrower = _repository.Update(borrowerEntity);
            return _mapper.Map<BorrowerModel>(updatedBorrower);
        }

        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }
    }
}

