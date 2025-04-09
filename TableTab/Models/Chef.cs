using System;
using System.Collections.Generic;
using TableTab.Models;


public class Chef : Account
{
    
    // It calls the base Account constructor to set common properties
    // and specifies "Chef" as the role.
    public Chef(int id, string name, string email, string passwordHash)
        : base(id, name, email, passwordHash, "Chef") 
    {
        
    }

    // Constructor for creating a new Chef object in code (before saving)
   
    public Chef(string name, string email)
        : base(name, email, "Chef")
    {
        // No additional Chef-specific setup needed in constructor for now
    }

   
    // Method to change the status of an order (e.g., "Processing", "Ready")
    public void UpdateOrderStatus(int orderId, string status)
    {
       
       
        Console.WriteLine("Chef action: Updating order " + orderId + " to status " + status);
    }

    // Method to adjust ingredient stock levels
    public void ManageIngredients(int ingredientId, int quantity)
    {
        
        Console.WriteLine("Chef action: Managing ingredient " + ingredientId + ", setting quantity " + quantity);
    }

    // Method to check if an item can be made based on ingredient stock
    public bool CheckIngredientAvailability(int itemId)
    {
       
        Console.WriteLine("Chef action: Checking ingredients for item " + itemId);
        
        return true; // Return true for now as a placeholder
    }

    // Method to mark a menu item as unavailable
    public void MarkItemOutOfStock(int itemId)
    {
       
        Console.WriteLine("Chef action: Marking item " + itemId + " as out of stock");
    }

    // Method to get a list of new orders for the kitchen view
    public List<Order> ViewIncomingOrders()
    {
        
        // for orders with a "New" or "Pending" status.
        Console.WriteLine("Chef action: Viewing incoming orders");
        // Return an empty list for now as a placeholder
       
        return new List<Order>();
    }
}