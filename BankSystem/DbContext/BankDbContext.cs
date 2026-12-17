using Microsoft.EntityFrameworkCore;
using BankSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;



namespace BankSystem.DbContext
{
    internal class BankDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=NationalBankDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankDbContext).Assembly);
        }

        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Transaction> Transactions => Set<Transaction>();   
        public DbSet<CustomerAccount> customerAccounts => Set<CustomerAccount>();
        public DbSet<Manager> Managers => Set<Manager>();
        public DbSet<Transaction> TransactionTypes => Set<Transaction>();

    }
}
