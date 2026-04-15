using OOP3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using OOP3.Models;

namespace OOP3.Services;

public class EmployeeService : CrudService<Employee>
{
    public Employee GetTopEmployee(List<Order> orders)
    {
        var topId = orders.GroupBy(o => o.EmployeeId)
                          .OrderByDescending(g => g.Count())
                          .FirstOrDefault()?.Key;
        return GetById(topId ?? -1);
    }
}