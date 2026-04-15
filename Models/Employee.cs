using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace OOP3.Models
{
    public class Employee : BaseEntity
    {
        public string TenNhanVien { get; set; }
        public string ChucVu { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }

        public Employee(int id, string ten, string chucVu, string sdt, string email)
            : base(id)
        {
            if (!Regex.IsMatch(sdt, @"^\d{10,11}$"))
                throw new Exception("SĐT không hợp lệ");

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("Email không hợp lệ");

            TenNhanVien = ten;
            ChucVu = chucVu;
            SDT = sdt;
            Email = email;
        }

        public string DisplayInfo()
        {
            return $"{TenNhanVien}";
        }
    }
}