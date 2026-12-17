using BankSystem.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Models
{
    internal class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!; // navigation property

        public string AccountNumber { get; set; } = null!;
        public Account Account { get; set; } = null!; //navigation property

        // Attributes on relationship
        public DateTime OwnershipStartDate { get; set; }
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
}
