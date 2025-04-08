using System;

namespace TableTab.Models
{
    // Base class for different account types like Admin, chef
    public abstract class Account
    {
        
        public int Id { get; protected set; }
        public string Name { get; protected set; }

    
        public string Email { get; protected set; }

        
        public string PasswordHash { get; protected set; }

        // Role of the user, like "Admin" or "Chef" (maps to 'type' in DB)
        public string Role { get; protected set; }

        // Constructor for when loading an existing account from the database
        protected Account(int id, string name, string email, string passwordHash, string role)
        {
            this.Id = id;
            this.Name = name;
            this.Email = email;
            this.PasswordHash = passwordHash;
            this.Role = role;
        }

        // Constructor for creating a new account object in code
        protected Account(string name, string email, string role)
        {
            
            this.Name = name;
            this.Email = email;
            this.Role = role;
            // Id will be set by the database when saved
            // PasswordHash will be set later using SetPasswordHash
        }


        protected Account()
        {

        }
        // Method used internally to set the password hash after hashing it // probably better implementation elsewhere
        internal void SetPasswordHash(string hashedPassword)
        {
            // Only set if the provided hash is not empty
            if (!string.IsNullOrWhiteSpace(hashedPassword))
            {
                this.PasswordHash = hashedPassword;
            }
        }

        // Method to update the account's name (in memory only)
        public virtual void ChangeName(string newName)
        {
            
            if (!string.IsNullOrWhiteSpace(newName))
            {
                this.Name = newName;
            }
        }

       
        public virtual void ChangeEmail(string newEmail)
        {
            
            if (!string.IsNullOrWhiteSpace(newEmail))
            {
                // Maybe add a simple check later if needed
                this.Email = newEmail;
            }
        }

        // Simple way to show account info as a string (e.g., for logs, bugs)
        public override string ToString()
        {
            return "Role: " + this.Role + ", Name: " + this.Name + ", Email: " + this.Email;
        }
    }
}