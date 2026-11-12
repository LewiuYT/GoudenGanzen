using BuurtLab.Web.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Data.Seeders;

public class BorrowerSeeder
{
    private readonly BuurtLabContext _ctx;

    public BorrowerSeeder()
    {
        _ctx = new BuurtLabContext();
    }
    public void Seed()
    {

        if (_ctx.BorrowerEntities.Any())
        {
            return;
        }

        var Borrower1 = new BorrowerEntity()
        {
            LastName = "Jan",
            FirstName = "jones",
            PhoneNumber = "1234567890",
            Email = "FakeEmail@example.com",
            Street = "123 Main St",
            City = "Anytown",
            PostalCode = "12345",
        };
        var Borrower2 = new BorrowerEntity()
        {
            LastName = "Vibranium",
            FirstName = "Smith",
            PhoneNumber = "0987654321",
            Email = "smith@example.com",
            Street = "456 Elm St",
            City = "Othertown",
            PostalCode = "67890",
        };
        var Borrower3 = new BorrowerEntity()
        {
            LastName = "Adamantium",
            FirstName = "Johnson",
            PhoneNumber = "1122334455",
            Email = "johnson@example.com",
            Street = "789 Oak St",
            City = "Sometown",
            PostalCode = "54321",
        };
        var Borrower4 = new BorrowerEntity()
        {
            LastName = "Unobtainium",
            FirstName = "Brown",
            PhoneNumber = "5566778899",
            Email = "brown@example.com",
            Street = "101 Pine St",
            City = "Another town",
            PostalCode = "98765",
        };

        _ctx.BorrowerEntities.Add(Borrower1);
        _ctx.BorrowerEntities.Add(Borrower2);
        _ctx.BorrowerEntities.Add(Borrower3);
        _ctx.BorrowerEntities.Add(Borrower4);
        _ctx.SaveChanges();
    }
}
}
