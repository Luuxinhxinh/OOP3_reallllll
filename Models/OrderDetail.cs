using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OOP3.Models
{
    public class OrderDetail
    {
        public int OrderId { get; set; }
        public int ShoeId { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        //public OrderDetail(int id, int orderId, int shoeId, int soLuong, decimal donGia)
        //    : base(id)
        //{
        //    if (soLuong <= 0 || donGia <= 0)
        //        throw new Exception("Invalid");

        //    OrderId = orderId;
        //    ShoeId = shoeId;
        //    SoLuong = soLuong;
        //    DonGia = donGia;
        //}

        public decimal GetTotal()
        {
            return SoLuong * DonGia;
        }
    }
}