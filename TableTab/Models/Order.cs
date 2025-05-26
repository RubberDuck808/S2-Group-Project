using DTO; // Assuming Status enum might be here or in TableTab.Models
using System; // For Guid, DateTime
using System.Collections.Generic; // For List

namespace TableTab.Models
{
    public class Order
    {
        public Guid Id { get; set; } // Changed to Guid to match your BasketModel
        public double TotalPrice { get; set; }
        public Table? Table { get; set; } // Make sure Table is also serializable
        public User? User { get; set; }   // Added as a public property, ensure User is serializable
        public DateTime OrderDate { get; set; }
        public Status Status { get; set; }
        public List<Item> Items { get; set; }

        // Parameterless constructor for JSON deserialization
        public Order()
        {
            Items = new List<Item>();
            // Initialize other properties to default values if necessary
            Id = Guid.NewGuid(); // Or leave it to be set by deserializer/constructor
            OrderDate = DateTime.UtcNow;
            Table = null; // Or new Table() if a default non-null table is expected
            User = null;  // Or new User()
        }

        public Order(Guid id, double totalPrice, Table? table, User? user, DateTime orderDate, Status status, List<Item>? items = null)
        {
            Id = id;
            TotalPrice = totalPrice;
            Table = table;
            User = user;
            OrderDate = orderDate;
            Status = status;
            Items = items ?? new List<Item>();
        }

        public void AddItem(Item item)
        {
            Items.Add(item);
        }

        public void RemoveItem(int itemId)
        {
            var itemToRemove = Items.Find(item => item.Id == itemId);
            if (itemToRemove != null)
            {
                Items.Remove(itemToRemove);
            }
        }
    }
}