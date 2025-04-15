using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TableTab.Models;   // Using Account, Admin, Chef, User from BLL.Models
using TableTab.Data;     // Using DBHelper from DAL project
using TableTab.Helpers;  // Using PasswordHelper from BLL.Helpers

namespace TableTab.Services 
{
    // This service handles logic related to user accounts.
    // It depends on DBHelper for data access and PasswordHelper for hashing.
    public class AccountService // Will need interface : public class AccountService : IAccountService
    {

            private readonly DBHelper _dbHelper;

            // Constructor where dependencies are injected.
            // We need DBHelper to talk to the database.
            public AccountService(DBHelper dbHelper)
            {
                _dbHelper = dbHelper;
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

                // Ask DBHelper to find the account by email. TODO : Implement this 

                //Account account = (Account)_dbHelper.GetTableDataByQRCodeAsync("");  //_dbHelper.GetAccountByEmail(email);
                /*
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
                                Console.WriteLine("Auth Info: Incorrect password provided for email: " + email); // Log email only in dev/debug
                                return null;
                            }*/
                return null;
            }

            // Registers a standard User account.


            public bool RegisterUser(string name, string email, string plainPassword)
            {

                return RegisterAccountInternal(name, email, plainPassword, "User");
            }

            // Registers a Chef account.

            public bool RegisterChef(string name, string email, string plainPassword)
            {

                return RegisterAccountInternal(name, email, plainPassword, "Chef");
            }

            // Registers an Admin account.

            public bool RegisterAdmin(string name, string email, string plainPassword)
            {

                return RegisterAccountInternal(name, email, plainPassword, "Admin");
            }


            // registration helper, probably will need to implement this elsewhere
            private bool RegisterAccountInternal(string name, string email, string plainPassword, string role)
            {

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(plainPassword))
                {
                    Console.WriteLine("Registration Error: Required fields (name, email, password) cannot be empty.");
                    return false;
                }


                // Check if the email is already used by asking DBHelper.
                /* Account existingAccount = _dbHelper.GetAccountByEmail(email); // placeholder implemented
                 if (existingAccount != null)
                 {
                     Console.WriteLine("Registration Info: Email '" + email + "' is already in use.");
                     return false; // Email already exists
                 }*/

                // Create the right type of Account object based on the role.
                Account newAccount = null; // Start with null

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
                    // This case should NOT be reached if called from public methods.
                    Console.WriteLine("Registration Error: Invalid role '" + role + "' specified internally.");
                    return false;
                }

                // Ask DBHelper to add the account.
                // The DBHelper's AddAccount method is responsible for calling PasswordHelper to hash the password.
                /*bool wasSuccessful = _dbHelper.AddAccount(newAccount, plainPassword);

                if (!wasSuccessful)
                {
                    // Log if DBHelper failed for some reason (e.g., database issue).
                    Console.WriteLine("Registration Error: DBHelper failed to add the account for " + email);
                }

                // Return the result from DBHelper.*/
                return true;
            }

            // Placeholder for getting an account by its ID.
            public Account GetAccountById(int id)
            {
                // Check for invalid ID
                if (id <= 0)
                {
                    Console.WriteLine("GetAccountById Error: Invalid ID provided: " + id);
                    return null;
                }
                // TODO: This requires a corresponding GetAccountById method in DBHelper.

                Console.WriteLine("GetAccountById requires implementation in DBHelper.");

                // Account result = _dbHelper.GetAccountById(id); // Example call

                return null; // Placeholder
            }

            // Placeholder for updating basic profile info (not password).
            public bool UpdateUserProfile(int accountId, string newName, string newEmail)
            {
                // Check for invalid inputs
                if (accountId <= 0 || string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newEmail))
                {
                    Console.WriteLine("UpdateUserProfile Error: Invalid input provided.");
                    return false;
                }
                // TODO: This requires an UpdateAccountDetails method in DBHelper.

                Console.WriteLine("UpdateUserProfile requires implementation in DBHelper.");

                // bool success = _dbHelper.UpdateAccountDetails(accountId, newName, newEmail); // Example call

                return false; // Placeholder
            }
        }
}