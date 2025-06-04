using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class AddItemResult
    {
        public bool Success { get; set; }
        public int? NewItemId { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
