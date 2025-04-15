using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class BasketItemDTO
    {
        public BasketItemDTO(int itemId, string itemName, double itemPrice)
        {
            ItemId = itemId;
            ItemName = itemName;
            ItemPrice = itemPrice;
        }

        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public double ItemPrice { get; set; }


    }
}
