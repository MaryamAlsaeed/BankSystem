using System;
using System.Collections.Generic;
using System.Text;
using BankSystem.Enums;

namespace BankSystem.Models
{
    internal class Account
    {
        public string AccountNumber { get; set; } //pk
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        public string BranchCode { get; set; }
        public Branch Branch { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();

    }
}
