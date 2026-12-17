using System;
using System.Collections.Generic;
using System.Text;
using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankSystem.Configurations
{
    internal class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> b)
        {
            b.HasKey(t => t.TransactionNumber);
            b.Property(t => t.TransactionDate).IsRequired();
            b.Property(t => t.Amount).IsRequired();
            b.Property(t => t.TransactionType).IsRequired();
            b.Property(t => t.Note).HasMaxLength(250);

            b.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
