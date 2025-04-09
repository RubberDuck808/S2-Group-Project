using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace Models
{
    public class AllAccounts
    {
        List<Account> accounts = new List<Account>();
        public void AddAccount(Account account)
        {
            accounts.Add(account);

        }
        
    }
}
