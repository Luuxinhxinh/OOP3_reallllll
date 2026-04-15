using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP3.Models;

namespace OOP3.Data;

public static class FakeData
{
    public static List<Manufacturer> Manufacturers = new();
    public static List<Shoe> Shoes = new();
    public static List<Customer> Customers = new();
    public static List<Employee> Employees = new();
    public static List<OrderDetail> OrderDetails = new();
    public static List<Order> Orders = new();

    public static void Init()
    {
        for (int i = 1; i <= 10; i++)
        {
            Manufacturers.Add(new Manufacturer(i, $"Manufacturer {i}", $"Address {i}", i % 2 == 0 ? "VN" : "USA", "090123456" + (i - 1), $"email{i}@brand.com"));

            Shoes.Add(new Shoe(i, $"Giày thể thao {i}", i % 2 == 0 ? "VN" : "USA", 200000 * i, 5 * i, i));

            Customers.Add(new Customer(i, $"Khách hàng {i}", $"customer{i}@gmail.com", "091234567" + (i - 1), "Hà Nội"));

            Employees.Add(new Employee(i, $"Nhân viên {i}", "Sale", "098888888" + (i - 1), $"staff{i}@store.com"));

            var order = new Order(i, DateTime.Now.AddDays(-i), i, i);
            var detail = new OrderDetail(i, i, i, 2 + i, 200000 * i);

            OrderDetails.Add(detail);
            order.CalculateTotal(new List<OrderDetail> { detail });
            Orders.Add(order);
        }
    }
}
