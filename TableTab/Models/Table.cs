namespace TableTab.Models
{
    public class Table
    {
        int id;
        Restaurant restaurant;
        string qrcode;
        public Table(int id, Restaurant restaurant, string qrcode)
        {
            this.id = id;
            this.restaurant = restaurant;
            this.qrcode = qrcode;
        }
    }
}
