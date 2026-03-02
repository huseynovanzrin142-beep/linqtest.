using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    class Program
    {
        static void Main(string[] args)
        {
            DataClasses1DataContext db = new DataClasses1DataContext();
            var products = from p in db.Products
                           select p;

            foreach (var item in products)
            {
                Console.WriteLine(item.ProductID + " " + item.ProductName);
            }


            var products2 = from p in db.Products
                           where p.UnitPrice > 50
                           select p;


            foreach (var item in products)
            {
                Console.WriteLine(item.ProductName + " " + item.UnitPrice);
            }


            var avg = (db.Products.Where(p => p.UnitPrice > 50).Select(p => p.UnitPrice)).Average();

            var products3 = from p in db.Products
                            where p.UnitPrice > avg
                            select p;
            foreach (var item in products)
            {
                Console.WriteLine(item.ProductName + " " + item.UnitPrice);
            }


            var products4 = from p in db.Products
                            where p.UnitPrice > avg
                            select new ProductModel
                            {
                                Name = p.ProductName,
                                Price = p.UnitPrice
                            };

            var empoyees = from e in db.Employees
                           where e.FirstName.Contains("a") 
                           orderby e.FirstName ascending
                           select e;

            foreach (var item in empoyees)
            {
                Console.WriteLine(item.FirstName + " " + item.LastName);

            }


            var result = from o in db.Orders
                         group o by o.CustomerID into g
                         where g.Count() > 5
                         select new
                         {
                             CustomerID = g.Key,
                             OrderCount = g.Count()
                         };


            foreach (var item in result) 
            {
            Console.WriteLine(item.CustomerID + " " + item.OrderCount);
            }

            var Result2 = from c in db.Customers
                          join o in db.Orders on c.CustomerID equals o.CustomerID
                          join s in db.Shippers on o.ShipVia equals s.ShipperID
                          join od in db.Order_Details on o.OrderID equals od.OrderID
                          select new
                          {
                              c.ContactName,
                              s.CompanyName,
                              s.Phone,
                              od.Quantity
                          };


            foreach (var item in Result2)
            {
             Console.WriteLine(item.ContactName + " " + item.CompanyName + " " + item.Phone + " " + item.Quantity);
            }




       



        }

        class ProductModel
        {
            public string Name { get; set; }
            public decimal? Price { get; set; }
        }
    }
}
