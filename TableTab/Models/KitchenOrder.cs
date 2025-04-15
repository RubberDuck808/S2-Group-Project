namespace TableTab.Models
{
    public class KitchenOrder
    {
        public int Id { get; set; }
        public string TotalPrice { get; set; } 
        public int TableNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();
        public string Status { get; set; } = "Pending";

        public static KitchenOrder Create(int id, double totalPrice, int tableNumber,
                                        List<Item> items, DateTime? orderDate = null)
        {
            return new KitchenOrder
            {
                Id = id,
                TotalPrice = $"${totalPrice:0.00}",
                TableNumber = tableNumber,
                OrderDate = orderDate ?? DateTime.Now,
                Items = items
            };
        }
    }
}