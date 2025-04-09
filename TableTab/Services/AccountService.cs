using TableTab.Models;
using TableTab.Data;
using TableTab.AccountQuery;
using DTO;
using TableTab.Helpers;

namespace TableTab.Services
{
    public class AccountService
    {
        private readonly LoginService _loginService;
        private readonly RegisterService _registerService;

        // Constructor where dependencies are injected.
        public AccountService(AccountQueryDB accountQueryDB)
        {
            // Create specialized services using the same DBHelper instance.
            _loginService = new LoginService(accountQueryDB);
            _registerService = new RegisterService(accountQueryDB);
        }

        // Delegate login/authentication functionality.
        public Account AuthenticateUser(string email, string plainPassword)
        {
            return _loginService.AuthenticateUser(email, plainPassword);
        }

        // Delegate registration functionality.
        public RegisterDTO RegisterUser(string username, string email, string plainPassword)
        {
            return _registerService.RegisterUser(username, email, plainPassword);
        }

        public RegisterDTO RegisterChef(string name, string email, string plainPassword)
        {
            return _registerService.RegisterChef(name, email, plainPassword);
        }

        public RegisterDTO RegisterAdmin(string name, string email, string plainPassword)
        {
            return _registerService.RegisterAdmin(name, email, plainPassword);
        }

       
        public Account GetAccountById(int id)
        {
            return _loginService.GetAccountById(id);
        }

        public bool UpdateUserProfile(int accountId, string newName, string newEmail)
        {
            return _loginService.UpdateUserProfile(accountId, newName, newEmail);
        }
    }
}
