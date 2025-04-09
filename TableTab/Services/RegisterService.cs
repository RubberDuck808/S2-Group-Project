using System;
using TableTab.Models;   // Using Account, Admin, Chef, User from BLL.Models
using TableTab.Data;     // Using DBHelper from DAL project
using TableTab.AccountQuery; //
using TableTab.Helpers;
using DTO;               // Using PasswordHelper from BLL.Helpers

namespace TableTab.Services
{
    public class RegisterService
    {
        private readonly DBHelper _dbHelper;
        private readonly AccountQueryDB _accountQueryDB;

        // Constructor where DBHelper is injected.
        public RegisterService(AccountQueryDB accountQuery)
        {
            
            _accountQueryDB = accountQuery;
        }

        // Registers a standard User account.
        public RegisterDTO RegisterUser(string username, string email, string plainPassword)
        {
            return RegisterAccountInternal(username, email, plainPassword, "User");
        }

        // Registers a Chef account.
        public RegisterDTO RegisterChef(string name, string email, string plainPassword)
        {
            return RegisterAccountInternal(name, email, plainPassword, "Chef");
        }

        // Registers an Admin account.
        public RegisterDTO RegisterAdmin(string name, string email, string plainPassword)
        {
            return RegisterAccountInternal(name, email, plainPassword, "Admin");
        }

        // Registration helper method.
        private RegisterDTO RegisterAccountInternal(string name, string email, string plainPassword, string role)
        {
            // Validate input fields.
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(plainPassword))
            {
                Console.WriteLine("Registration Error: Required fields (name, email, password) cannot be empty.");
                return null;
            }

            // Check if the email is already used.
            Account existingAccount = _accountQueryDB.GetAccountByEmail(email);
            if (existingAccount != null)
            {
                Console.WriteLine("Registration Info: Email '" + email + "' is already in use.");
                return null;
            }

            // Create the correct Account type based on the role.
            Account newAccount = null;
            if (string.Equals(role, "User", StringComparison.OrdinalIgnoreCase))
            {
                newAccount = new User(name, email);
            }
            else if (string.Equals(role, "Chef", StringComparison.OrdinalIgnoreCase))
            {
                newAccount = new Chef(name, email);
            }
            else if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                newAccount = new Admin(name, email);
            }
            else
            {
                Console.WriteLine("Registration Error: Invalid role '" + role + "' specified internally.");
                return null;
            }

            // Hash the password using PasswordHelper.
            string hashedPassword = PasswordHelper.HashPassword(plainPassword);

            // Ask DBHelper to add the account.
            bool wasSuccessful = _accountQueryDB.AddAccount(newAccount, hashedPassword);
            if (!wasSuccessful)
            {
                Console.WriteLine("Registration Error: DBHelper failed to add the account for " + email);
                return null;
            }

            // Return the DTO with registration information.
            return new RegisterDTO();
        }
    }
}
