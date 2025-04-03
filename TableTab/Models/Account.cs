using System.Net;

namespace TableTab.Models
{
    public abstract class Account
    {
        string name;
        string password;
        string email;

        public void ChangeName(string newName)
        {
            name = newName;
        }

        public void ChangePassword(string newPassword)
        {
            password = newPassword;
        }

        public void ChangeEmail(string newEmail)
        {
            email = newEmail;
        }


    }
}
