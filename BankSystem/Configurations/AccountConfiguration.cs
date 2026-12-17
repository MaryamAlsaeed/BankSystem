using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Configurations
{
    internal class AccountConfiguration : IEntityTypeConfiguration<Account>
    {

        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Account> b)
        {
            b.HasKey(a => a.AccountNumber);
            b.Property(a => a.AccountNumber).HasMaxLength(20);
            b.Property(a => a.CurrentBalance).IsRequired();
            b.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);
            b.Property(a => a.OpeningDate).IsRequired();
            b.Property(a => a.BranchCode).IsRequired();

            b.HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
