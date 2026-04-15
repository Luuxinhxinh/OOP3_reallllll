using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OOP3.Models;

namespace OOP3.Services;

public class OrderService : CrudService<Order>
{
    public Order GetOrderWithHighestValue()
    {
        return items.OrderByDescending(o => o.TongTien).FirstOrDefault();
    }
    public decimal GetGrandTotal(List<OrderDetail> details) => details.Sum(d => d.GetTotal());
    public Order GetHighestValueOrder() => items.MaxBy(o => o.TongTien);
}