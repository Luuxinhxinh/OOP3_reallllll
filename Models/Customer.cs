using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace OOP3.Models
{
    public class Customer : BaseEntity
    {
        public string TenKhachHang { get; set; }
        public string Email { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }

        public Customer(int id, string name, string email, string sdt, string diaChi)
            : base(id)
        {
            if (string.IsNullOrEmpty(name))
                throw new Exception("Tên không hợp lệ");

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("Email không hợp lệ");

            if (!Regex.IsMatch(sdt, @"^\d{10,11}$"))
                throw new Exception("SĐT không hợp lệ");

            TenKhachHang = name;
            Email = email;
            SDT = sdt;
            DiaChi = diaChi;
        }

        public string DisplayInfo()
        {
            return $"{TenKhachHang}";
        }
    }
}