namespace TableTab.Models
{
    public class KitchenOrder
    {
        public int Id { get; set; }
        public string TotalPrice { get; set; } 
        public int TableNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public List<string> Items { get; set; } = new List<string>();
        public string Status { get; set; } = "Pending";

        public static KitchenOrder Create(int id, double totalPrice, int tableNumber,
                                        List<string> items, DateTime? orderDate = null)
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