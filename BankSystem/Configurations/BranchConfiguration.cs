using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BankSystem.Models;

namespace BankSystem.Configurations
{
    internal class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> b)
        {
            b.HasKey(b => b.Code);
            b.Property(b => b.Code).HasMaxLength(10).IsRequired();
            b.Property(b => b.Name).HasMaxLength(100).IsRequired();
            b.Property(b => b.Address).HasMaxLength(200).IsRequired();
            b.Property(b => b.PhoneNumber).HasMaxLength(15).IsRequired();

            // 1:1 relationship between Branch and Manager (fk is unique automatically)
            b.HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Branch>(b => b.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
