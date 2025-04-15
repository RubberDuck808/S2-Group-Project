using DTO;
namespace TableTab.Models
{
    public class KitchenOrder
    {
        public int Id { get; set; }
        public string TotalPrice { get; set; } 
        public int TableNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public List<BasketItemDTO> Items { get; set; } = new List<BasketItemDTO>();
        public string Status { get; set; } = "Pending";

        public static KitchenOrder Create(int id, double totalPrice, int tableNumber,
                                        List<BasketItemDTO> items, DateTime? orderDate = null)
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
        /*public KitchenOrder(List<Item> items) 
        {
            Items = items;
        }*/
    }
}