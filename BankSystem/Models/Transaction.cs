using BankSystem.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Models
{
    internal class Transaction
    {
        public int TransactionNumber { get; set; } //pk
        public DateOnly TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Note { get; set; }

        public string AccountNumber { get; set; }
        public Account Account { get; set; } = null!;

    }
}
