using DTO;
using Microsoft.Identity.Client;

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
        public List<BasketItemDTO> Items;
        public int Id { get; set; }
        public double TotalPrice { get; set; }
        public DateTime OrderDate { get; private set; }
        public Status Status { get;private set; }
        public Table Table { get { return table; } }
        public Order(int id, double totalprice, Table table, User user, DateTime orderdate, Status status)
        {
            this.id = id;
            this.totalprice = totalprice;
            this.table = table;
            this.user = user;
            this.orderdate = orderdate;
            this.status = status;
        }
        public Order(int id, double totalprice, Table table, User user, DateTime orderdate, Status status, List<BasketItemDTO> items)
        {
            this.id = id;
            this.totalprice = totalprice;
            this.table = table;
            this.user = user;
            this.orderdate = orderdate;
            this.status = status;
            this.Items = items;
        }
    }
}
