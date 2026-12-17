using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSystem.Configurations
{
    internal class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> b)
        {
            b.Property(m => m.FullName).IsRequired();
            b.Property(m => m.Email).IsRequired();
            b.Property(m => m.PhoneNumber).IsRequired();
            b.HasIndex(m => m.Email).IsUnique();
        }
    }
}
