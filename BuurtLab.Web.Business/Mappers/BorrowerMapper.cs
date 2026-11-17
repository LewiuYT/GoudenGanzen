using BuurtLab.Web.Data.Entities;
using BuurtLab.Web.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Business.Mappers;


public sealed class BorrowerMapper
{
    public BorrowerModel ToModel(BorrowerEntity entity)
    {
        if (entity == null) return null;
        return new BorrowerModel    
        {
            Id = entity.Id,
            LastName = entity.LastName,
            FirstName = entity.FirstName,
            PhoneNumber = entity.PhoneNumber,
            Email = entity.Email,
            Street = entity.Street,
            City = entity.City,
            PostalCode = entity.PostalCode
            
        };
    }
    public BorrowerEntity ToEntity(BorrowerModel model)
    {
        if (model == null) return null;
        return new BorrowerEntity   
        {
            Id = model.Id,
            LastName = model.LastName,
            FirstName = model.FirstName,
            PhoneNumber = model.PhoneNumber,
            Email = model.Email,
            Street = model.Street,
            City = model.City,
            PostalCode = model.PostalCode
        };
    }
    public void UpdateEntity(BorrowerEntity entity, BorrowerModel model)
    {
        if (entity == null || model == null) return;
        entity.LastName = model.LastName;
        entity.FirstName = model.FirstName;
        entity.PhoneNumber = model.PhoneNumber;
        entity.Email = model.Email;
        entity.Street = model.Street;
        entity.City = model.City;
        entity.PostalCode = model.PostalCode;
    }
}


