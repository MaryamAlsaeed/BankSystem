using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Configurations
{
    internal class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> b)
        {
            b.HasKey(x => new { x.CustomerId, x.AccountNumber });
            b.Property(x => x.OwnershipType).HasConversion<string>().HasMaxLength(20);
            b.Property(x => x.AccountStatus).HasConversion<string>().HasMaxLength(20);

            b.HasOne(x => x.Customer)
             .WithMany(c => c.CustomerAccounts)
             .HasForeignKey(x => x.CustomerId);

            b.HasOne(x => x.Account)
             .WithMany(a => a.CustomerAccounts)
             .HasForeignKey(x => x.AccountNumber);
        }
    }
}
