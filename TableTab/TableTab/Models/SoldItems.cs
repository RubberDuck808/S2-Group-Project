namespace TableTab.Models
{
    public class SoldItems
    {
        int id;
        Restaurant restaurant;
        Order order;
        int quantity;
        double subtotal;
        List<Item> items;
        public SoldItems(int id, Restaurant restaurant, Order order, int quantity, double subtotal, List<Item> items)
        {
            this.id = id;
            this.restaurant = restaurant;
            this.order = order;
            this.quantity = quantity;
            this.subtotal = subtotal;
            this.items = items;
        }
    }
}
