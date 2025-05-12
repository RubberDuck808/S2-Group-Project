namespace TableTab.Models
{
    public class Order
    {
        int id;
        double totalprice;
        Table table;
        User user;
        DateTime orderdate;
        Status status;
        List<Item> items;
        public Order(int id, double totalprice, Table table, User user, DateTime orderdate, Status status)
        {
            this.id = id;
            this.totalprice = totalprice;
            this.table = table;
            this.user = user;
            this.orderdate = orderdate;
            this.status = status;
        }
    }
}
