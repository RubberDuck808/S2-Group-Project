
using System;

namespace TableTab.Models
{
    public class TableViewModel
    {
        public int DbId { get; set; }
        public int RestaurantId { get; set; }
        public string QrCodeImagePath { get; set; }      
        public string UserInputTableNumber { get; set; } 
        public string UniqueIdUUID { get; set; }         
        public DateTime CreatedDate { get; set; }        
    }
}