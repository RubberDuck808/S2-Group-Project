using System;
using TableTab.Models;   // Using Account, Admin, Chef, User from BLL.Models
using TableTab.Helpers;
using DTO;
using TableTab.AccountQuery;               // Using PasswordHelper from BLL.Helpers

namespace TableTab.Services
{
    public class LoginService
    {
        private readonly AccountQueryDB _accountQueryDB;

        
        public LoginService(AccountQueryDB accountQueryDB)
        {
            _accountQueryDB = accountQueryDB;
        }

        // Tries to log a user in.
        // Returns the Account object if successful, otherwise returns null.
        public Account AuthenticateUser(string email, string plainPassword)
        {
            // Check if email or password are empty before proceeding.
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(plainPassword))
            {
                Console.WriteLine("Auth Error: Email or password was empty.");
                return null;
            }

           
            Account account = _accountQueryDB.GetAccountByEmail(email);

            if (account == null)
            {
                Console.WriteLine("Auth Info: Account not found for provided email.");
                return null;
            }

            // Use PasswordHelper to compare the provided password with the stored hash.
            bool passwordMatches = PasswordHelper.VerifyPassword(plainPassword, account.PasswordHash);

            if (passwordMatches)
            {
                return account;
            }
            else
            {
                Console.WriteLine("Auth Info: Incorrect password provided for email: " + email);
                return null;
            }
        }

        // Placeholder for getting an account by its ID.
        public Account GetAccountById(int id)
        {
            if (id <= 0)
            {
                Console.WriteLine("GetAccountById Error: Invalid ID provided: " + id);
                return null;
            }

            Console.WriteLine("GetAccountById requires implementation in DBHelper.");
            // Example: Account result = _dbHelper.GetAccountById(id);
            return null; // Placeholder
        }

        // Placeholder for updating basic profile info (not password).
        public bool UpdateUserProfile(int accountId, string newName, string newEmail)
        {
            if (accountId <= 0 || string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newEmail))
            {
                Console.WriteLine("UpdateUserProfile Error: Invalid input provided.");
                return false;
            }
            Console.WriteLine("UpdateUserProfile requires implementation in AccountQueryDB.");
            // Example: bool success = _dbHelper.UpdateAccountDetails(accountId, newName, newEmail);
            return false; // Placeholder
        }
    }
}
