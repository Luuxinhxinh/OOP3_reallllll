using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OOP3.Models;

namespace OOP3.Services;

public class CustomerService : CrudService<Customer>
{
    public Customer GetTopCustomer(List<Order> orders)
    {
        var topId = orders.GroupBy(o => o.CustomerId)
                          .OrderByDescending(g => g.Count())
                          .FirstOrDefault()?.Key;
        return GetById(topId ?? -1);
    }
}