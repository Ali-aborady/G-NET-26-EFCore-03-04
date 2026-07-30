using EF_Core_3_4;
using EF_Core_3_4.Models;
using EF_Core_3_4.Models.Enums;
using Microsoft.EntityFrameworkCore;

public class Program
{
    static void Main()
    {
        using var db = new BankDbContext();

        db.Database.Migrate();

        while (true)
        {
            Console.Clear();
            ShowMenu();

            int choice = ReadInt("Enter choice: ");

            Console.Clear();

            switch (choice)
            {
                case 1:
                    AddCustomer(db);
                    Pause();
                    break;

                case 2:
                    OpenAccount(db);
                    Pause();
                    break;

                case 3:
                    UpdateAccountStatus(db);
                    Pause();
                    break;

                case 4:
                    RemoveAccountFromCustomer(db);
                    Pause();
                    break;

                case 5:
                    ListCustomers(db);
                    Pause();
                    break;

                case 0:
                    Console.WriteLine("Connection closed. Goodbye.");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    Pause();
                    break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("        National Bank - Management       ");
        Console.WriteLine("========================================");
        Console.WriteLine("1) Add a new Customer");
        Console.WriteLine("2) Open a new Account for a Customer");
        Console.WriteLine("3) Update Account Status (Active / Closed)");
        Console.WriteLine("4) Remove an Account from a Customer");
        Console.WriteLine("5) List all Customers (with accounts)");
        Console.WriteLine("0) Exit");
        Console.WriteLine("----------------------------------------");
    }

    static void AddCustomer(BankDbContext db)
    {
        Console.WriteLine("--- Add New Customer ---");

        string fullName = ReadString("Full Name: ");
        string nationalId = ReadString("National ID: ");
        DateTime dob = ReadDate("Date of Birth (yyyy-MM-dd): ");
        string email = ReadString("Email: ");
        string phone = ReadString("Phone: ");
        string address = ReadString("Address: ");

        Console.WriteLine("Customer Type:");
        Console.WriteLine("1) Individual");
        Console.WriteLine("2) Business");

        int typeChoice = ReadInt("Choice: ");

        if (typeChoice != 1 && typeChoice != 2)
        {
            Console.WriteLine("Invalid customer type.");
            return;
        }

        bool nationalIdExists = db.Customers.Any(c => c.NationalId == nationalId);
        if (nationalIdExists)
        {
            Console.WriteLine("A customer with this National ID already exists.");
            return;
        }

        Customer customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = (CustomerType)typeChoice
        };

        db.Customers.Add(customer);
        db.SaveChanges();

        Console.WriteLine($"Customer created successfully. CustomerId = {customer.CustomerId}");
    }

    static void OpenAccount(BankDbContext db)
    {
        Console.WriteLine("--- Open New Account ---");

        string accountNumber = ReadString("Account Number: ");

        Console.WriteLine("Account Type:");
        Console.WriteLine("1) Savings");
        Console.WriteLine("2) Current");
        Console.WriteLine("3) Business");

        int accountTypeChoice = ReadInt("Choice: ");

        if (accountTypeChoice < 1 || accountTypeChoice > 3)
        {
            Console.WriteLine("Invalid account type.");
            return;
        }

        string branchCode = ReadString("Branch Code: ");
        int customerId = ReadInt("Customer Id: ");

        Console.WriteLine("Ownership Role:");
        Console.WriteLine("1) Primary");
        Console.WriteLine("2) CoHolder");

        int ownershipChoice = ReadInt("Choice: ");

        if (ownershipChoice != 1 && ownershipChoice != 2)
        {
            Console.WriteLine("Invalid ownership role.");
            return;
        }

        Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

        Branch? branch = db.Branches.FirstOrDefault(b => b.Code == branchCode);
        if (branch == null)
        {
            Console.WriteLine("Branch does not exist.");
            return;
        }

        Customer? customer = db.Customers.Find(customerId);
        if (customer == null)
        {
            Console.WriteLine("Customer does not exist.");
            return;
        }

        bool accountExists = db.Accounts.Any(a => a.AccountNumber == accountNumber);
        if (accountExists)
        {
            Console.WriteLine("Account number already exists.");
            return;
        }

        Account account = new Account
        {
            AccountNumber = accountNumber,
            AccountType = (AccountType)accountTypeChoice,
            OpeningDate = DateTime.Now,
            CurrentBalance = 0,
            BranchId = branch.BranchId
        };

        CustomerAccount customerAccount = new CustomerAccount
        {
            Customer = customer,
            Account = account,
            OwnershipStartDate = DateTime.Now,
            OwnershipType = (OwnershipType)ownershipChoice,
            AccountStatus = AccountStatus.Active
        };

        db.CustomerAccounts.Add(customerAccount);
        db.SaveChanges();

        Console.WriteLine(
            $"Account '{accountNumber}' created and linked to customer {customerId} as {(OwnershipType)ownershipChoice} owner."
        );
    }

    static void UpdateAccountStatus(BankDbContext db)
    {
        Console.WriteLine("--- Update Account Status ---");

        string accountNumber = ReadString("Account Number: ");
        int customerId = ReadInt("Customer Id: ");

        CustomerAccount? customerAccount = db.CustomerAccounts
            .Include(ca => ca.Account)
            .FirstOrDefault(ca =>
                ca.CustomerId == customerId &&
                ca.Account.AccountNumber == accountNumber);

        if (customerAccount == null)
        {
            Console.WriteLine("No ownership link found for this customer and account.");
            return;
        }

        customerAccount.AccountStatus =
            customerAccount.AccountStatus == AccountStatus.Active
                ? AccountStatus.Closed
                : AccountStatus.Active;

        db.SaveChanges();

        Console.WriteLine($"Status updated to {customerAccount.AccountStatus}.");
    }

    static void RemoveAccountFromCustomer(BankDbContext db)
    {
        Console.WriteLine("--- Remove Account From Customer ---");

        string accountNumber = ReadString("Account Number: ");
        int customerId = ReadInt("Customer Id: ");

        CustomerAccount? customerAccount = db.CustomerAccounts
            .Include(ca => ca.Account)
            .FirstOrDefault(ca =>
                ca.CustomerId == customerId &&
                ca.Account.AccountNumber == accountNumber);

        if (customerAccount == null)
        {
            Console.WriteLine("Ownership link not found.");
            return;
        }

        Account account = customerAccount.Account;

        db.CustomerAccounts.Remove(customerAccount);
        db.SaveChanges();

        bool hasOtherOwners = db.CustomerAccounts.Any(ca => ca.AccountId == account.AccountId);

        if (!hasOtherOwners)
        {
            db.Accounts.Remove(account);
            db.SaveChanges();

            Console.WriteLine("Ownership link deleted.");
            Console.WriteLine($"That was the last owner — account '{accountNumber}' was also removed.");
        }
        else
        {
            Console.WriteLine("Ownership link deleted.");
        }
    }

    static void ListCustomers(BankDbContext db)
    {
        Console.WriteLine("--- All Customers ---");

        var customers = db.Customers
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
            .ToList();

        foreach (var customer in customers)
        {
            Console.WriteLine($"#{customer.CustomerId} {customer.FullName} ({customer.CustomerType})");

            if (!customer.CustomerAccounts.Any())
            {
                Console.WriteLine("   (no accounts)");
                continue;
            }

            foreach (var ca in customer.CustomerAccounts)
            {
                Console.WriteLine(
                    $"   {ca.Account.AccountNumber}   {ca.Account.AccountType}   Balance: {ca.Account.CurrentBalance:C}   {ca.OwnershipType}   {ca.AccountStatus}   @ {ca.Account.Branch.Name}"
                );
            }
        }
    }

    static string ReadString(string message)
    {
        string? input;

        do
        {
            Console.Write(message);
            input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty.");
            }

        } while (string.IsNullOrWhiteSpace(input));

        return input.Trim();
    }

    static int ReadInt(string message)
    {
        int value;

        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out value))
            {
                return value;
            }

            Console.WriteLine("Invalid number. Please try again.");
        }
    }

    static DateTime ReadDate(string message)
    {
        DateTime value;

        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (DateTime.TryParse(input, out value))
            {
                return value;
            }

            Console.WriteLine("Invalid date. Please use yyyy-MM-dd format.");
        }
    }

    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey();
    }
}