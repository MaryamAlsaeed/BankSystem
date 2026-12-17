using BankSystem.DbContext;
using BankSystem.Enums;
using BankSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BankDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("        National Bank Management        ");
                Console.WriteLine("========================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.WriteLine();
                Console.Write("Enter choice: ");

                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddNewCustomer(context);
                        break;
                    case "2":
                        OpenNewAccount(context);
                        break;
                    case "3":
                        UpdateAccountStatus(context);
                        break;
                    case "4":
                        RemoveAccountFromCustomer(context);
                        break;
                    case "5":
                        ListAllCustomers(context);
                        break;
                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number between 0 and 5.");
                        break;
                }

                Pause();
            }
        }

        // ==========================================
        // Option 1: Add a new Customer
        // ==========================================
        static void AddNewCustomer(BankDbContext context)
        {
            Console.WriteLine("--- Add New Customer ---");

            string fullName = ReadRequiredString("Full Name: ");
            string nationalId = ReadRequiredString("National ID: ");

            DateOnly dob;
            while (true)
            {
                Console.Write("Date of Birth (yyyy-MM-dd): ");
                if (DateOnly.TryParse(Console.ReadLine(), out dob))
                    break;
                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (e.g., 2000-01-25).");
            }

            string email = ReadRequiredString("Email: ");
            string phone = ReadRequiredString("Phone: ");
            string address = ReadRequiredString("Address: ");

            CustomerType customerType;
            while (true)
            {
                Console.WriteLine("Customer Type:");
                Console.WriteLine("1) Individual");
                Console.WriteLine("2) Business");
                Console.Write("Choice: ");
                string? typeInput = Console.ReadLine()?.Trim();

                if (typeInput == "1") { customerType = CustomerType.Individual; break; }
                if (typeInput == "2") { customerType = CustomerType.Business; break; }
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            }

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
        }

        // ==========================================
        // Option 2: Open a new Account for a Customer
        // ==========================================
        static void OpenNewAccount(BankDbContext context)
        {
            Console.WriteLine("--- Open New Account ---");

            string accountNumber = ReadRequiredString("Account Number: ");

            AccountType accountType;
            while (true)
            {
                Console.WriteLine("Account Type:");
                Console.WriteLine("1) Savings");
                Console.WriteLine("2) Current");
                Console.WriteLine("3) Business");
                Console.Write("Choice: ");
                string? typeInput = Console.ReadLine()?.Trim();

                if (typeInput == "1") { accountType = AccountType.Savings; break; }
                if (typeInput == "2") { accountType = AccountType.Current; break; }
                if (typeInput == "3") { accountType = AccountType.Business; break; }
                Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
            }

            string branchCode = ReadRequiredString("Branch Code: ");
            int customerId = ReadInt("Customer Id: ");

            OwnershipType ownershipType;
            while (true)
            {
                Console.WriteLine("Ownership Role:");
                Console.WriteLine("1) Primary");
                Console.WriteLine("2) CoHolder");
                Console.Write("Choice: ");
                string? roleInput = Console.ReadLine()?.Trim();

                if (roleInput == "1") { ownershipType = OwnershipType.Primary; break; }
                if (roleInput == "2") { ownershipType = OwnershipType.CoHolder; break; }
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            }

            Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

            bool branchExists = context.Branches.Any(b => b.Code == branchCode);
            if (!branchExists)
            {
                Console.WriteLine($"Error: Branch '{branchCode}' does not exist.");
                return;
            }

            bool customerExists = context.Customers.Any(c => c.Id == customerId);
            if (!customerExists)
            {
                Console.WriteLine($"Error: Customer #{customerId} does not exist.");
                return;
            }

            bool accountExists = context.Accounts.Any(a => a.AccountNumber == accountNumber);
            if (!accountExists)
            {
                var account = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    CurrentBalance = 0m,
                    OpeningDate = DateTime.Now,
                    BranchCode = branchCode
                };
                context.Accounts.Add(account);
            }

            bool linkExists = context.customerAccounts
                .Any(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);

            if (linkExists)
            {
                Console.WriteLine($"Error: Customer #{customerId} is already linked to account '{accountNumber}'.");
                return;
            }

            var customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipType,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };

            context.customerAccounts.Add(customerAccount);
            context.SaveChanges();

            Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner.");
        }

        // ==========================================
        // Option 3: Update Account Status
        // ==========================================
        static void UpdateAccountStatus(BankDbContext context)
        {
            Console.WriteLine("--- Update Account Status ---");

            string accountNumber = ReadRequiredString("Account Number: ");
            int customerId = ReadInt("Customer Id: ");

            var link = context.customerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (link == null)
            {
                Console.WriteLine("Error: No matching account link found for this customer.");
                return;
            }

            AccountStatus newStatus;
            while (true)
            {
                Console.WriteLine("New Status:");
                Console.WriteLine("1) Active");
                Console.WriteLine("2) Closed");
                Console.Write("Choice: ");
                string? statusInput = Console.ReadLine()?.Trim();

                if (statusInput == "1") { newStatus = AccountStatus.Active; break; }
                if (statusInput == "2") { newStatus = AccountStatus.Closed; break; }
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            }

            link.AccountStatus = newStatus;
            context.SaveChanges();

            Console.WriteLine($"Status updated to {newStatus}.");
        }

        // ==========================================
        // Option 4: Remove an Account from a Customer
        // ==========================================
        static void RemoveAccountFromCustomer(BankDbContext context)
        {
            Console.WriteLine("--- Remove Account From Customer ---");

            string accountNumber = ReadRequiredString("Account Number: ");
            int customerId = ReadInt("Customer Id: ");

            var link = context.customerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

            if (link == null)
            {
                Console.WriteLine("Error: No matching account link found for this customer.");
                return;
            }

            context.customerAccounts.Remove(link);
            context.SaveChanges();
            Console.WriteLine("Ownership link deleted.");

            bool hasOtherOwners = context.customerAccounts.Any(ca => ca.AccountNumber == accountNumber);
            if (!hasOtherOwners)
            {
                var account = context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
                if (account != null)
                {
                    context.Accounts.Remove(account);
                    context.SaveChanges();
                    Console.WriteLine($"That was the last owner; account '{accountNumber}' was also removed.");
                }
            }
        }

        // ==========================================
        // Option 5: List all Customers (with accounts)
        // ==========================================
        static void ListAllCustomers(BankDbContext context)
        {
            Console.WriteLine("--- All Customers ---");

            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .ToList();

            if (!customers.Any())
            {
                Console.WriteLine("No customers found.");
                return;
            }

            foreach (var c in customers)
            {
                Console.WriteLine($"#{c.Id} {c.FullName} ({c.CustomerType})");

                if (!c.CustomerAccounts.Any())
                {
                    Console.WriteLine("   (no accounts)");
                    continue;
                }

                foreach (var ca in c.CustomerAccounts)
                {
                    var a = ca.Account;
                    Console.WriteLine($"   {a.AccountNumber}  {a.AccountType,-10}  Balance: {a.CurrentBalance,12:N2}  {ca.OwnershipType,-8}  {ca.AccountStatus,-6}  @{a.Branch.Name}");
                }
            }
        }

        // ==========================================
        // Helper Methods (Input Validation)
        // ==========================================
        static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Invalid number. Please enter a valid integer.");
            }
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }
    }
}
