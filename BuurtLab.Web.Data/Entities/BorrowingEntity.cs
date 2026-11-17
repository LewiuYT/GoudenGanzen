using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace BuurtLab.Web.Data.Entities;

public class BorrowingEntity {
    public int Id { get; set; }
    public int BorrowerId { get; set; }
    public int LoanDurationDays { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

    public virtual BorrowerEntity Borrower { get; set; }
    public virtual ICollection<MaterialEntity> Materials { get; set; } = new List<MaterialEntity>();
}
