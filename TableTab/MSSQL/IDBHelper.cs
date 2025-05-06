using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace MSSQL
{
    public interface IDBHelper
    {
        Task<Table?> GetTableDataByQRCodeAsync(string qrcode);
    }
}
