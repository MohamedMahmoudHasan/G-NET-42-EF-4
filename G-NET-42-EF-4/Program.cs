using Castle.Core.Resource;
using G_NET_42_EF_4.Enums;
using G_NET_42_EF_4.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace G_NET_42_EF_4
{
    public class Program
    {
        static void Main(string[] args)
        {
            using BankAppDbContext db = new BankAppDbContext();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===================================");
                Console.WriteLine("   National Bank Management");
                Console.WriteLine("===================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.WriteLine("===================================");
                Console.Write("Enter choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewCustomer(db);
                        break;
                    case "2":
                        OpenNewAccount(db);
                        break;
                    case "3":
                        UpdateAccountStatus(db);
                        break;
                    case "4":
                        RemoveAccountFromCustomer(db);
                        break;
                    case "5":
                        ListAllCustomers(db);
                        break;
                    case "0":
                        Console.WriteLine("Exiting... Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey();
            }


        }

        static void AddNewCustomer(BankAppDbContext context)
        {
            try
            {
                Console.WriteLine("\n--- Add New Customer ---");

                Console.Write("Full Name: ");
                string name = Console.ReadLine();

                Console.Write("National ID: ");
                string nationalId = Console.ReadLine();

                Console.Write("Date of Birth (yyyy-MM-dd): ");
                DateTime dob = DateTime.Parse(Console.ReadLine());

                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Phone: ");
                string phone = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                Console.Write("Customer Type (1-Individual/2-Business): ");
                CustomerType type = (CustomerType)Enum.Parse(typeof(CustomerType), Console.ReadLine());

                // بعد ما تجمع الداتا:
                var customer = new Customer
                {
                    FullName = name,
                    NationalId = nationalId,
                    DateOfBirth = dob,
                    Email = email,
                    PhoneNumber = phone,
                    Address = address,
                    CustomerType = type

                };
                context.Customers.Add(customer);
                context.SaveChanges();

                Console.WriteLine($"Customer created successfully. Customer Name = {customer.FullName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}. Please enter data in correct format.");
            }
        }
        static void OpenNewAccount(BankAppDbContext context)
        {
            Console.WriteLine("\n--- Open New Account ---");

            Console.Write("Account Type (1-Savings/2-Current/3-Business): ");
            AccountType accType = (AccountType)Enum.Parse(typeof(AccountType), Console.ReadLine());

            Console.Write("Ownership Type (1-Primary/2-CoHolder): ");
            OwnershipType Ownership = (OwnershipType)Enum.Parse(typeof(OwnershipType), Console.ReadLine());

            Console.Write("Branch Code: ");
            int branchCode = int.Parse(Console.ReadLine());

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            var branch = context.Branches.Find(branchCode);
            var customer = context.Customers.Find(customerId);

            if (branch == null || customer == null)
            {
                Console.WriteLine("Error: Invalid Branch Code or Customer Id.");
                return;
            }

            var account = new Account
            {
                BranchCode = branchCode,
                CurrentBalance = 0,
                AccountType = accType,
            };

            var link = new CustomerAccount
            {
                Customer = customer,
                Account = account,
                OwnershipType = Ownership,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };

            context.Accounts.Add(account);
            context.CustomerAccounts.Add(link);
            context.SaveChanges();

            Console.WriteLine($"Account '{account.AccountNumber}' created and linked to customer {customerId} successfully.");
        }
        static void UpdateAccountStatus(BankAppDbContext context)
        {
            Console.WriteLine("\n--- Update Account Status ---");

            Console.Write("Account Number: ");
            int accNum = int.Parse(Console.ReadLine());
            Console.Write("Customer Number: ");
            int custNum = int.Parse(Console.ReadLine());


            var account = context.CustomerAccounts.Find(accNum, custNum);
            if (account == null)
            {
                Console.WriteLine("Error: Account not found.");
                return;
            }

            Console.Write("New Status (1-Active/2-Closed): ");
            AccountStatus newStatus = (AccountStatus)Enum.Parse(typeof(AccountStatus), Console.ReadLine());

            account.AccountStatus = newStatus;
            context.SaveChanges();

            Console.WriteLine($"Account '{accNum}' status updated to {newStatus}.");
        }
        static void RemoveAccountFromCustomer(BankAppDbContext context)
        {
            Console.WriteLine("\n--- Remove Account From Customer ---");

            Console.Write("Account Number: ");
            int accNum = int.Parse(Console.ReadLine());
            Console.Write("Customer Number: ");
            int custNum = int.Parse(Console.ReadLine());


            var account = context.CustomerAccounts.Find(accNum, custNum);
            if (account == null)
            {
                Console.WriteLine("Error: Account not found.");
                return;
            }

            context.CustomerAccounts.Remove(account);
            context.SaveChanges();

            bool hasOtherOwners = context.CustomerAccounts.Any(ca => ca.AccountId == accNum && ca.CustomerId != custNum);

            if (hasOtherOwners)
            {
                var accToRemove = context.Accounts.Find(accNum);
                context.Accounts.Remove(accToRemove);
            }


        }
        static void ListAllCustomers(BankAppDbContext context)
        {
            Console.WriteLine("\n--- All Customers and Their Accounts ---");
            var customers = context.Customers
                            .Include(c => c.CustomerAccounts)
                            .ThenInclude(ca => ca.Account)
                            .ThenInclude(a => a.Branch)
                            .ToList();
            foreach (var customer in customers)
            {
                Console.WriteLine($"\nCustomer: {customer.FullName} (ID: {customer.Id})");
                Console.WriteLine($"Type: {customer.CustomerType} | Email: {customer.Email}");
                Console.WriteLine(new string('-', 40));

                if (customer.CustomerAccounts != null && customer.CustomerAccounts.Any())
                {
                    Console.WriteLine("{0,-15} {1,-10} {2,-12} {3,-10} {4}",
                        "Acc Number", "Type", "Balance", "Status", "Branch");

                    foreach (var link in customer.CustomerAccounts)
                    {
                        var acc = link.Account;

                        Console.WriteLine("{0,-15} {1,-10} {2,-12} {3,-10} {4}",
                            acc.AccountNumber,
                            acc.AccountType,
                            acc.CurrentBalance,
                            link.AccountStatus,
                            acc.Branch?.Name ?? "N/A");
                    }
                }
                else
                {
                    Console.WriteLine("   (no accounts found for this customer)");
                }
            }
        }
    }
}
