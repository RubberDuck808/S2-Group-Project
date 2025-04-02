using System.Net;

namespace TableTab.Models
{
    public class Account
    {
        private string name;
        private string password;
        private string email;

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
