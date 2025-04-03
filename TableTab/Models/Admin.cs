using System;
using System.Collections.Generic;
using TableTab.Models;

namespace TableTab.Models
{
    public class Admin : Account
    {
        // Constructor for loading an existing Admin from the database
        // It calls the base Account constructor to set common properties
        // and specifies "Admin" as the role.

        public Admin(int id, string name, string email, string passwordHash)
            : base(id, name, email, passwordHash, "Admin") 
        {
            
        }

        // Constructor for creating a new Admin object
        // It calls the base Account constructor.
        public Admin(string name, string email)
            : base(name, email, "Admin") 
        {
            
        }

    
        // Method for an Admin to add a new user account (like another Admin or a Chef)
        public void AddAccount(Account account) 
        {
           
            Console.WriteLine("Admin action: Adding account for " + account.Email + " with role " + account.Role);
        }

       
        public void RemoveAccount(int accountId)
        {
            
            Console.WriteLine("Admin action: Removing account with ID " + accountId);
        }

        // Method to update details of a menu
        public void UpdateMenu(Menu menu) 
        {
            
            Console.WriteLine("Admin action: Updating menu with ID " + menu.Id); // Assumes Menu has an Id
        }

        // Method to add a new item to a menu
        public void AddMenuItem(Item item) 
        {
          
            Console.WriteLine("Admin action: Adding menu item '" + item.Name + "'"); // item.name doesnt work ? ? ?
        }

        // Method to remove an item from a menu
        public void RemoveMenuItem(int itemId) // item.id?
        {
       
            Console.WriteLine("Admin action: Removing menu item with ID " + itemId);
        }

        // Method to update an existing menu item
        public void UpdateMenuItem(Item item) // Needs an 'Item' class defined elsewhere
        {
       
            Console.WriteLine("Admin action: Updating menu item with ID " + item.Id); // Assumes Item has an Id
        }

        // Method to change restaurant settings
        public void ConfigureRestaurantSettings(Restaurant restaurant) // Needs a 'Restaurant' class defined elsewhere
        {
            
            Console.WriteLine("Admin action: Configuring settings for restaurant " + restaurant.Id); 
        }

       /* // Method to view sales or other analytics data / FUTURE IMPLEMENTATION ?
        public Dictionary<string, object> ViewAnalytics(DateTime startDate, DateTime endDate)
        {
            Console.WriteLine("Admin action: Viewing analytics from " + startDate.ToShortDateString() + " to " + endDate.ToShortDateString());
            // Return an empty dictionary for now as a placeholder
            return new Dictionary<string, object>();
        }*/
    }
}