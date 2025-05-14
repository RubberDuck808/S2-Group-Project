using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TableTab.Interfaces
{
    public interface IPaymentService
    {
        string CreateCheckoutSession(long amountInCents, string description = "Your Order");
    }
}
