using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace Interfaces
{
    public interface IAccountService
    {
        Account AuthenticateUser(string email, string plainPassword);

        bool RegisterUser(string name, string email, string plainPassword);

        bool RegisterChef(string name, string email, string plainPassword);

        bool RegisterAdmin(string name, string email, string plainPassword);

        Account GetAccountById(int id);
        Account GetAccountByEmail(string email);    

        bool UpdateUserProfile(int accountId, string newName, string newEmail);
        
        Task<bool> UpdatePasswordAsync(int accountId, string newPlainPassword);


    }
}
