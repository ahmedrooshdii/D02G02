using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace D02G02
{
    internal class OrderService
    {
        public IEnumerable<string> GetCustomerOrders(int customerId)
        {
            if (customerId <= 0)
                return Enumerable.Empty<string>();
                //return new List<string>();

            return new[] { "Laptop, Phone" };
        }
    }
}
