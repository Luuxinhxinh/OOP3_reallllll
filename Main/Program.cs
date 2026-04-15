using OOP3.Data;
using OOP3.Models;
using OOP3.Services;

// Khởi tạo dữ liệu mẫu
FakeData.Init();

// Khởi tạo các Service
var shoeSvc = new ShoeService(); shoeSvc.AddRange(FakeData.Shoes);
var orderSvc = new OrderService(); orderSvc.AddRange(FakeData.Orders);
var custSvc = new CustomerService(); custSvc.AddRange(FakeData.Customers);
var empSvc = new EmployeeService(); empSvc.AddRange(FakeData.Employees);

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("========== KẾT QUẢ KIỂM TRA HỆ THỐNG ==========");

// --- YÊU CẦU 1 & 4 ---
Console.WriteLine("\n1. Danh sách tên sản phẩm:");
shoeSvc.GetAllNames().ForEach(name => Console.WriteLine($"- {name}"));

// --- YÊU CẦU 2 ---
Console.WriteLine("\n2. Lọc giày (Giá > 1M & SL > 0):");
shoeSvc.GetFilteredShoes().ForEach(s => Console.WriteLine($"- {s.TenSanPham} | {s.GiaCa:N0}đ | SL: {s.SoLuong}"));

// --- YÊU CẦU 3 ---
Console.WriteLine("\n3. Sắp xếp giày (Giá tăng, SL giảm):");
shoeSvc.GetSortedShoes().ForEach(s => Console.WriteLine($"- {s.TenSanPham} | Giá: {s.GiaCa:N0} | SL: {s.SoLuong}"));

// --- YÊU CẦU 4 ---
Console.WriteLine("\n4. Danh sách Tên sản phẩm + Giá (Anonymous Object):");
var anonymousData = shoeSvc.GetNameAndPrice();
foreach (var item in anonymousData)
{
    // Truy cập trực tiếp vào các thuộc tính của anonymous object
    Console.WriteLine($"- Sản phẩm: {item.TenSanPham} | Giá niêm yết: {item.GiaCa:N0}đ");
}

// --- YÊU CẦU 5 ---
Console.WriteLine("\n4. Đếm số lượng giày theo Xuất xứ:");
foreach (var item in shoeSvc.CountByOrigin())
{
    Console.WriteLine($"// {item.Key}: {item.Value}");
}

// --- YÊU CẦU 6 & 7 ---
Console.WriteLine($"\n5. Tổng số lượng giày trong kho: {shoeSvc.GetTotalStock()}");
Console.WriteLine($"6. Tổng tiền tất cả OrderDetail: {orderSvc.GetGrandTotal(FakeData.OrderDetails):N0} VNĐ");

// --- YÊU CẦU 8 ---
Console.WriteLine($"\n7. Giày cao nhất: {shoeSvc.GetMostExpensive()?.TenSanPham} ({shoeSvc.GetMostExpensive()?.GiaCa:N0}đ)");
Console.WriteLine($"8. Giày thấp nhất: {shoeSvc.GetCheapest()?.TenSanPham} ({shoeSvc.GetCheapest()?.GiaCa:N0}đ)");

// --- YÊU CẦU 9 (JOIN) ---
Console.WriteLine("\n9. Join Shoe và Manufacturer:");
foreach (var item in shoeSvc.GetShoeWithManufacturer(FakeData.Manufacturers))
{
    Console.WriteLine($"- Giày: {item.TenSanPham} | NSX: {item.TenNhaSanXuat}");
}

// --- YÊU CẦU 10 & 11 ---
Console.WriteLine("\n10. Tổng số lượng bán theo từng giày:");
foreach (var item in shoeSvc.GetTotalSoldQuantity(FakeData.OrderDetails))
{
    Console.WriteLine($"- {item.ShoeName}: Đã bán {item.TotalSold}");
}

Console.WriteLine("\n11. Top 3 sản phẩm bán chạy nhất:");
shoeSvc.GetTop3BestSelling(FakeData.OrderDetails).ForEach(s => Console.WriteLine($"- {s.TenSanPham}"));

// --- YÊU CẦU 12, 13, 14, 15 ---
Console.WriteLine($"\n12. Khách hàng mua nhiều đơn nhất: {custSvc.GetTopCustomer(FakeData.Orders)?.TenKhachHang}");
Console.WriteLine($"13. Nhân viên xử lý nhiều đơn nhất: {empSvc.GetTopEmployee(FakeData.Orders)?.TenNhanVien}");
Console.WriteLine($"14. Đơn hàng có giá trị cao nhất: ID {orderSvc.GetHighestValueOrder()?.Id} ({orderSvc.GetHighestValueOrder()?.TongTien:N0}đ)");

Console.WriteLine("\n===============================================");