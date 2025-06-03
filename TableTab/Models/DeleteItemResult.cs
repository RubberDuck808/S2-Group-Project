using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class DeleteItemResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ImagePathToPotentiallyDelete { get; set; } // Path of the image associated with the deleted item
    }
}
