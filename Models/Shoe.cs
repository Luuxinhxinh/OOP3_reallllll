using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP3.Models
{
    public class Shoe : BaseEntity
    {
        public string TenSanPham { get; set; }
        public string XuatXu { get; set; }
        public decimal GiaCa { get; set; }
        public int SoLuong { get; set; }
        public int IdM { get; set; }

        public Shoe(int id, string ten, string xuatXu, decimal gia, int soLuong, int idM)
            : base(id)
        {
            if (string.IsNullOrEmpty(ten) || ten.Length < 3)
                throw new Exception("Tên không hợp lệ");

            if (gia <= 0)
                throw new Exception("Giá phải > 0");

            if (soLuong < 0)
                throw new Exception("Số lượng >= 0");

            TenSanPham = ten;
            XuatXu = xuatXu;
            GiaCa = gia;
            SoLuong = soLuong;
            IdM = idM;
        }

        public void UpdateStock(int quantity)
        {
            if (SoLuong + quantity < 0)
                throw new Exception("Không đủ hàng");

            SoLuong += quantity;
        }

        public string DisplayInfo()
        {
            return $"{TenSanPham} - {GiaCa}";
        }
    }
}