using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace BankSystem.Models
{
    internal class Branch
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;

        public int ManagerId { get; set; }
        public Manager Manager { get; set; } = null!;
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
