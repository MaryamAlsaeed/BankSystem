using BankSystem.Enums;
using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Seeding
{
    internal class BankSeed
    {
        public static void Apply(ModelBuilder mb)
        {
            mb.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Omar Hassan", Email = "omar@nbank.com", PhoneNumber = "01000000001", HireDate = new DateOnly(2018, 3, 1) },
                new Manager { Id = 2, FullName = "Sara Adel", Email = "sara@nbank.com", PhoneNumber = "01000000002", HireDate = new DateOnly(2020, 7, 15) });

            mb.Entity<Branch>().HasData(
                new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "Tahrir Square, Cairo", PhoneNumber = "0225000000", ManagerId = 1 },
                new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "Corniche, Alexandria", PhoneNumber = "0345000000", ManagerId = 2 });

            mb.Entity<Customer>().HasData(
                new Customer { Id = 1, FullName = "Ahmed Ali", NationalId = "29001010000001", DateOfBirth = new DateOnly(1990, 1, 1), Email = "ahmed@mail.com", PhoneNumber = "01011111111", CustomerType = CustomerType.Individual },
                new Customer { Id = 2, FullName = "Nile Trading LLC", NationalId = "20000000000002", DateOfBirth = new DateOnly(2010, 5, 20), Email = "info@niletrading.com", PhoneNumber = "01022222222", CustomerType = CustomerType.Business }); // <-- لو لسه عليها خط أحمر، افتحي CustomerType.cs واكتبي الاسم الصح

            mb.Entity<Account>().HasData(
                new Account { AccountNumber = "2001-CUR", AccountType = AccountType.Current, CurrentBalance = 15400m, OpeningDate = new DateTime(2024, 1, 10), BranchCode = "CAI-01" },
                new Account { AccountNumber = "3000-BUS", AccountType = AccountType.Business, CurrentBalance = 120000m, OpeningDate = new DateTime(2024, 2, 5), BranchCode = "ALX-01" });

            mb.Entity<CustomerAccount>().HasData(
                new CustomerAccount { CustomerId = 1, AccountNumber = "2001-CUR", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2024, 1, 10) },
                new CustomerAccount { CustomerId = 2, AccountNumber = "3000-BUS", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2024, 2, 5) });
        }
    }
}
