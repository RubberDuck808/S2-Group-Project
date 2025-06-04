using Interfaces;
using TableTab.Helpers;
using TableTab.Models;


namespace TableTab.Services
{
    // This service handles logic related to user accounts.
    // It depends on DBHelper for data access and PasswordHelper for hashing.
    public class AccountService:IAccountService // Will need interface : public class AccountService : IAccountService
    {
        private readonly LoginService _loginService;
        private readonly RegisterService _registerService;

        
        public AccountService(LoginService loginService, RegisterService registerService)
        {
            _loginService = loginService ?? throw new ArgumentNullException(nameof(loginService));
            _registerService = registerService ?? throw new ArgumentNullException(nameof(registerService));
        }

        //  Login Delegations  // WIP

        // Authenticate User 
        public Account AuthenticateUser(string email, string plainPassword)
        {
            // Delegate to LoginService
            return _loginService.AuthenticateUser(email, plainPassword);
        }

        // Get Account By ID 
        public Account GetAccountById(int id)
        {
            
            return _loginService.GetAccountById(id); 
        }
        public Account GetAccountByEmail(string email)
        {
            return _loginService.GetAccountByEmail(email);
        }


        // Update Profile 
        public bool UpdateUserProfile(int accountId, string newName, string newEmail)
        {
            
            return _loginService.UpdateUserProfile(accountId, newName, newEmail); 
        }
        public async Task<bool> UpdatePasswordAsync(int accountId, string newPlainPassword)
        {
            if (string.IsNullOrWhiteSpace(newPlainPassword))
                return false;

            string hashedPassword = PasswordHelper.HashPassword(newPlainPassword);

            var account = _loginService.GetAccountById(accountId);
            if (account == null) return false;

            return await _loginService.UpdateAccountAsync(
                account.Id,
                account.Name,
                account.Email,
                account.Role,
                hashedPassword
            );
        }



        // --- Registration Delegations ---

        // Register User 
        public bool RegisterUser(string username, string email, string plainPassword)
        {
            
            return _registerService.RegisterUser(username, email, plainPassword);
        }

        // Register Chef 
        public bool RegisterChef(string name, string email, string plainPassword)
        {
            
            return _registerService.RegisterChef(name, email, plainPassword);
        }

        // Register Admin 
        public bool RegisterAdmin(string name, string email, string plainPassword)
        {
            
            return _registerService.RegisterAdmin(name, email, plainPassword);
        }
    }
}