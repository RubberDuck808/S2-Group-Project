using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace Interfaces
{
    public interface IMenuService
    {
        List<MenuItem> GetMenuItems();
        
    }
}
