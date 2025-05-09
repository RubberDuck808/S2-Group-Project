namespace TableTab.Models
{
    public class Table
    {
        public int Id { get; set; }
        public Restaurant Restaurant { get; set; }
        public string QrCode { get; set; }

        public Table(int id, Restaurant restaurant, string qrCode)
        {
            Id = id; Restaurant = restaurant; QrCode = qrCode;
        }

        public Table() { }

    }
}
