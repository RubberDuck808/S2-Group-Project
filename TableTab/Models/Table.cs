namespace TableTab.Models
{
    public class Table
    {
        public int Id { get; set; }
        public string TableNumber { get; set; }
        public Restaurant Restaurant { get; set; }
        public string QrCode { get; set; }

        public Table(int id, Restaurant restaurant, string qrCode)
        {
            Id = id; Restaurant = restaurant; QrCode = qrCode;
        }

        public Table(int id, string tableNumber, Restaurant restaurant, string qrCode)
        {
            Id = id; TableNumber = tableNumber; Restaurant = restaurant; QrCode = qrCode;
        }
        public Table() { }

    }
}
