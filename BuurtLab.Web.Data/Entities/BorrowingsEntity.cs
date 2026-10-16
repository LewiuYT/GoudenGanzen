using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Data.Entities;

public class BorrowingsEntity {
    public int id { get; set; }
    public int? BorrowerId { get; set; }
    public int? BookId { get; set; }
    public DateTime? BorrowedDate { get; set; }
}
