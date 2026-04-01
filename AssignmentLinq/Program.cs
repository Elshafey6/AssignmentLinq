using AssignmentLinq.Data;
using AssignmentLinq.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols.Configuration;
namespace AssignmentLinq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _context = new ApplicationDbContext();

            #region: 1- Customers Names + Emails
            //var customers = _context.Customers
            //    .Select(c => new
            //    {
            //        c.FirstName,
            //        c.LastName,
            //        c.Email
            //    });

            //foreach (var item in customers)
            //{
            //    Console.WriteLine($"{item.FirstName} , {item.LastName} , {item.Email}");
            //}
            #endregion


            #region 2- Orders by staff_id = 3
            //var orders = _context.Orders
            //    .Where(o => o.StaffId == 3);

            //foreach (var item in orders)
            //{
            //    Console.WriteLine($"{item.StaffId} , {item.OrderId} , {item.OrderDate} , {item.OrderStatus}");
            //}
            #endregion


            #region 3- Mountain Bikes
            //var products = _context.Products
            //    .Where(p => p.Category.CategoryName == "Mountain Bikes");

            //foreach (var item in products)
            //{
            //    Console.WriteLine($"{item.CategoryId} , {item.ProductName}");
            //}
            #endregion


            #region 4- Orders per store
            //var ordersPerStore = _context.Orders
            //    .GroupBy(o => o.StoreId)
            //    .Select(g => new
            //    {
            //        StoreId = g.Key,
            //        Count = g.Count()
            //    });

            //foreach (var item in ordersPerStore)
            //{
            //    Console.WriteLine($"{item.StoreId} , {item.Count}");
            //}
            #endregion


            #region 5- Not shipped orders
            //var notShipped = _context.Orders
            //    .Where(o => o.ShippedDate == null);

            //foreach (var item in notShipped)
            //{
            //    Console.WriteLine($"{item.OrderId} , {item.OrderDate} ");
            //}
            #endregion


            #region 6- Customer + orders count
            //var customerOrders = _context.Customers
            //    .Select(c => new
            //    {
            //        Name = c.FirstName + " " + c.LastName,
            //        Count = c.Orders.Count()
            //    });

            //foreach (var item in customerOrders)
            //{
            //    Console.WriteLine($"{item.Name} , {item.Count}");
            //}
            #endregion


            #region 7- Products never ordered
            //var neverOrdered = _context.Products
            //    .Where(p => !_context.OrderItems.Any(o => o.ProductId == p.ProductId));

            //foreach (var item in neverOrdered)
            //{
            //    Console.WriteLine($"{item.ProductName}");
            //}
            #endregion


            #region 8- Products with stock < 5
            //var lowStock = _context.Stocks
            //    .Where(s => s.Quantity < 5)
            //    .Select(s => s.Product)
            //    .Distinct();

            //foreach (var item in lowStock)
            //{
            //    Console.WriteLine($"{item.ProductName} , {item.ModelYear} , {item.ListPrice}");
            //}
            #endregion


            #region 9- First product
            //var firstProduct = _context.Products.FirstOrDefault();

            //if (firstProduct != null)
            //    Console.WriteLine($"{firstProduct.ProductName}");
            #endregion


            #region 10- Products by year
            //var productsByYear = _context.Products
            //    .Where(p => p.ModelYear == 2018);

            //foreach (var item in productsByYear)
            //{
            //    Console.WriteLine($"{item.ProductName} , {item.ModelYear}");
            //}
            #endregion


            #region 11- Product + times ordered
            //var productOrders = _context.OrderItems
            //    .GroupBy(o => o.ProductId)
            //    .Select(g => new
            //    {
            //        ProductId = g.Key,
            //        Count = g.Count()
            //    });

            //foreach (var item in productOrders)
            //{
            //    Console.WriteLine($"{item.ProductId} , {item.Count}");
            //}
            #endregion


            #region 12- Count products in category
            //var count = _context.Products
            //    .Count(p => p.CategoryId == 1);

            //Console.WriteLine(count);
            #endregion


            #region 13- Average price
            //var avg = _context.Products
            //    .Average(p => p.ListPrice);

            //Console.WriteLine(avg);
            #endregion


            #region 14- Product by ID
            //var productById = _context.Products
            //    .FirstOrDefault(p => p.ProductId == 1);

            //if (productById != null)
            //    Console.WriteLine($"{productById.ProductId} , {productById.ProductName}");
            #endregion


            #region 15- Products quantity > 3
            //var highQty = _context.OrderItems
            //    .Where(o => o.Quantity > 3)
            //    .Select(o => o.Product)
            //    .Distinct();

            //foreach (var item in highQty)
            //{
            //    Console.WriteLine($"{item.ProductId} , {item.ProductName}");
            //}
            #endregion


            #region 16- Staff + orders count
            //var staffOrders = _context.Staffs
            //    .Select(s => new
            //    {
            //        Name = s.FirstName + " " + s.LastName,
            //        Count = s.Orders.Count()
            //    });

            //foreach (var item in staffOrders)
            //{
            //    Console.WriteLine($"{item.Name} , {item.Count}");
            //}
            #endregion


            #region 17- Active staff
            //var activeStaff = _context.Staffs
            //    .Where(s => s.Active == 1)
            //    .Select(s => new
            //    {
            //        s.FirstName ,
            //        s.LastName,
            //        s.Phone
            //    });

            //foreach (var item in activeStaff)
            //{
            //    Console.WriteLine($"{item.FirstName} , {item.LastName} , {item.Phone}");
            //}
            #endregion


            #region 18- Product + brand + category
            //var details = _context.Products
            //    .Select(p => new
            //    {
            //        p.ProductName,
            //        Brand = p.Brand.BrandName,
            //        Category = p.Category.CategoryName
            //    });

            //foreach (var item in details)
            //{
            //    Console.WriteLine($"{item.ProductName} , {item.Brand} , {item.Category}");
            //}
            #endregion


            #region 19- Completed orders
            //var completed = _context.Orders
            //    .Where(o => o.OrderStatus == 4);

            //foreach (var item in completed)
            //{
            //    Console.WriteLine($"{item.OrderId} , {item.OrderDate} , {item.OrderStatus}");
            //}
            #endregion


            #region 20- Product + total sold
            //var totalSold = _context.OrderItems
            //    .GroupBy(o => o.ProductId)
            //    .Select(g => new
            //    {
            //        ProductId = g.Key,
            //        Total = g.Sum(x => x.Quantity)
            //    });

            //foreach (var item in totalSold)
            //{
            //    Console.WriteLine($"{item.ProductId} , {item.Total}");
            //}
            #endregion
        
        }
    }
}
