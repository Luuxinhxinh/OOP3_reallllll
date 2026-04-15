using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OOP3.Models;

namespace OOP3.Services;

public class ShoeService : CrudService<Shoe>
{
    public List<Shoe> GetTop3BestSelling(List<OrderDetail> details)
    {
        return details.GroupBy(d => d.ShoeId)
                      .OrderByDescending(g => g.Sum(x => x.SoLuong))
                      .Take(3)
                      .Select(g => GetById(g.Key))
                      .Where(s => s != null)
                      .ToList();
    }
    public dynamic GetTotalSoldQuantity(List<OrderDetail> details)
    {
        return details.GroupBy(d => d.ShoeId)
                      .Select(g => new {
                          ShoeName = items.FirstOrDefault(s => s.Id == g.Key)?.TenSanPham,
                          TotalSold = g.Sum(x => x.SoLuong)
                      }).ToList();
    }
    public dynamic GetShoeWithManufacturer(List<Manufacturer> mans)
    {
        return items.Join(mans,
            s => s.IdM,
            m => m.Id,
            (s, m) => new { s.TenSanPham, m.TenNhaSanXuat }).ToList();
    }
    public List<string> GetAllNames() => items.Select(s => s.TenSanPham).ToList();
    public List<Shoe> GetFilteredShoes() => items.Where(s => s.GiaCa > 1000000 && s.SoLuong > 0).ToList();
    public List<Shoe> GetSortedShoes() => items.OrderBy(s => s.GiaCa).ThenByDescending(s => s.SoLuong).ToList();
    public dynamic GetNameAndPrice() => items.Select(s => new { s.TenSanPham, s.GiaCa }).ToList();
    public Dictionary<string, int> CountByOrigin() => items.GroupBy(s => s.XuatXu).ToDictionary(g => g.Key, g => g.Count());
    public int GetTotalStock() => items.Sum(s => s.SoLuong);
    public Shoe GetMostExpensive() => items.OrderByDescending(s => s.GiaCa).FirstOrDefault();

    public Shoe GetCheapest() => items.OrderBy(s => s.GiaCa).FirstOrDefault();
}