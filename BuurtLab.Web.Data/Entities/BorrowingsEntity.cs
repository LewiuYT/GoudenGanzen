using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Data.Entities;

public class BorrowingsEntity
{
    public int Id { get; set; }

    public int BorrowerId { get; set; }
    public BorrowerEntity Borrower { get; set; } = null!;

    public int MaterialId { get; set; }
    public MaterialEntity Material { get; set; } = null!;

    public DateTime BorrowedDate { get; set; }
}