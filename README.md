# National Bank Management System (`BankSystem`)

A C# Console Application built with **Entity Framework Core (Code-First)** and **SQL Server** to manage bank branches, managers, customers, joint bank accounts, and transactions. Developed as part of the ASP.NET / EF Core track assignment.

## Features

* **Code-First Data Layer:** Entity models translated from the ER diagram (`Branch`, `Manager`, `Customer`, `Account`, `CustomerAccount`, and `Transaction`) with enums (`AccountType`, `AccountStatus`, `CustomerType`, `OwnershipType`, `TransactionType`).
* **Fluent API Configurations:** Separated entity configuration classes under `Configurations/` (implementing `IEntityTypeConfiguration<T>`) to define primary keys, foreign keys, constraints, enum conversions, and delete behaviors.
* **Migrations & Data Seeding:** Managed database schema creation (`InitialCreate`) and initial seed data (`SeedData`) via `BankSeed` for managers, branches, customers, accounts, and customer-account links.
* **Interactive Console Menu:** A looped, input-validated.

## Tech Stack

* **.NET / C#** (.NET 10)
* **Entity Framework Core** (`Microsoft.EntityFrameworkCore.SqlServer` & `Tools` 9.0.23)
* **SQL Server**

## Project Structure

```text
BankSystem/
├── Configurations/   # Fluent API entity configurations
├── DbContext/        # BankDbContext & database setup
├── Enums/            # AccountType, AccountStatus, CustomerType, OwnershipType, TransactionType
├── Migrations/       # EF Core migrations (InitialCreate, SeedData)
├── Models/           # Domain entities (Branch, Manager, Customer, Account, CustomerAccount, Transaction)
├── Seeding/          # BankSeed initial data
└── Program.cs        # Interactive console menu & CRUD operations
