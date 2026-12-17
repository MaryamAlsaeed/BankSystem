using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace BankSystem.Configurations
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> b)
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.FullName).IsRequired();
            b.Property(c => c.Email).IsRequired();
            b.Property(c => c.PhoneNumber).IsRequired();
            b.HasIndex(c => c.Email).IsUnique();
            b.Property(c => c.Address).HasMaxLength(200);
            b.HasIndex(c => c.NationalId).IsUnique();
        }
    }
}
