using DTO;
using TableTab.Models;

public class Order
{
    // Properties are generally preferred over public fields
    public int Id { get; set; }
    public double TotalPrice { get; set; }
    public Table Table { get; set; } // Ensure Table class has properties like TableNumber or Name
    public User User { get; set; }   // Ensure User class has properties like UserName or Id
    public DateTime OrderDate { get; set; }
    public Status Status { get; set; } // Ensure Status class has properties like Name or Description
    public List<BasketItemDTO> Items { get; set; } = new List<BasketItemDTO>(); // Initialize to avoid nulls

    // Parameterless constructor is often useful for model binding and serialization
    public Order() { }

    // Your existing constructor - can still be useful
    public Order(int id, double totalprice, Table table, User user, DateTime orderdate, Status status, List<BasketItemDTO> items)
    {
        this.Id = id;
        this.TotalPrice = totalprice;
        this.Table = table;
        this.User = user;
        this.OrderDate = orderdate;
        this.Status = status;
        this.Items = items ?? new List<BasketItemDTO>();
    }
}