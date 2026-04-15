using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OOP3.Models
{
    public class Order : BaseEntity
    {
        public DateTime NgayDat { get; set; }
        public int CustomerId { get; set; }
        public int EmployeeId { get; set; }
        public decimal TongTien { get; set; }

        public Order(int id, DateTime ngayDat, int customerId, int employeeId)
            : base(id)
        {
            if (ngayDat > DateTime.Now)
                throw new Exception("Ngày không hợp lệ");

            NgayDat = ngayDat;
            CustomerId = customerId;
            EmployeeId = employeeId;
        }

        public void CalculateTotal(List<OrderDetail> details)
        {
            TongTien = details.Sum(d => d.GetTotal());
        }

        public string DisplayInfo()
        {
            return $"Order {Id} - {TongTien}";
        }
    }
}