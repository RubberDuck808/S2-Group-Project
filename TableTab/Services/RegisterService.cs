using System;
using TableTab.Models;
using TableTab.AccountQuery; 
using TableTab.Helpers;
using DTO; 

namespace TableTab.Services 
{
    public class RegisterService
    {
        
        private readonly AccountQueryDB _accountQueryDB;

        
        public RegisterService(AccountQueryDB accountQuery)
        {
            _accountQueryDB = accountQuery ?? throw new ArgumentNullException(nameof(accountQuery));
        }

        
        public bool RegisterUser(string username, string email, string plainPassword)
        {
            // Delegate to the internal method, specifying the "User" role
            return RegisterAccountInternal(username, email, plainPassword, "User");
        }

        // Optional: Keep these if needed elsewhere, also returning bool
        public bool RegisterChef(string name, string email, string plainPassword)
        {
            return RegisterAccountInternal(name, email, plainPassword, "Chef");
        }

        public bool RegisterAdmin(string name, string email, string plainPassword)
        {
            return RegisterAccountInternal(name, email, plainPassword, "Admin");
        }

        // Internal helper method 
        private bool RegisterAccountInternal(string name, string email, string plainPassword, string role)
        {
            // Basic input validation 
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(plainPassword))
            {
                Console.WriteLine($"Registration Error: Required fields cannot be empty. Name: '{name}', Email: '{email}'");
                return false; 
            }

            // Check if email already exists using DAL
            Account existingAccount = _accountQueryDB.GetAccountByEmail(email);
            if (existingAccount != null)
            {
                Console.WriteLine($"Registration Info: Email '{email}' is already in use.");
                return false; // Indicate failure (email taken)
            }

            // Create the appropriate Account model based on role
            Account newAccount;
            switch (role.ToLowerInvariant()) // case-insensitive comparison
            {
                case "user":
                    newAccount = new User(name, email);
                    break;
                case "chef":
                    newAccount = new Chef(name, email);
                    break;
                case "admin":
                    newAccount = new Admin(name, email);
                    break;
                default:
                    Console.WriteLine($"Registration Error: Invalid role '{role}' specified.");
                    return false; // Indicate failure (invalid role)
            }

            // Hash the password
            string hashedPassword = PasswordHelper.HashPassword(plainPassword);

            // Attempt to add the account via DAL
            bool wasSuccessful = _accountQueryDB.AddAccount(newAccount, hashedPassword);

            if (!wasSuccessful)
            {
                
                Console.WriteLine($"Registration Error: Failed to add account for {email} in the database.");
                return false; // (DB error)
            }

            // Log success
            Console.WriteLine($"Successfully registered {role}: {email}");
            return true; 
        }
    }
}