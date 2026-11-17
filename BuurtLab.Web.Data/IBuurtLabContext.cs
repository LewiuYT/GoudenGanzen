using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuurtLab.Web.Data;

public interface IBuurtLabContext {
    DbSet<BorrowerEntity> BorrowerEntities { get; set; }
    DbSet<BorrowingsEntity> BorrowingEntities { get; set; }
    DbSet<MaterialEntity> MaterialEntities { get; set; }
}