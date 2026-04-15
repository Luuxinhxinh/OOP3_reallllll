using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OOP3.Models
{
    public class Manufacturer : BaseEntity
    {
        public string TenNhaSanXuat { get; set; }
        public string DiaChi { get; set; }
        public string QuocGia { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }

        public Manufacturer(int id, string ten, string diaChi, string quocGia, string sdt, string email)
            : base(id)
        {
            if (string.IsNullOrEmpty(ten) || ten.Length < 3)
                throw new Exception("Tên không hợp lệ");

            if (!Regex.IsMatch(sdt, @"^\d{10,11}$"))
                throw new Exception("SĐT không hợp lệ");

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("Email không hợp lệ");

            TenNhaSanXuat = ten;
            DiaChi = diaChi;
            QuocGia = quocGia;
            SDT = sdt;
            Email = email;
        }

        public string DisplayInfo()
        {
            return $"{TenNhaSanXuat} - {QuocGia}";
        }
    }
}
