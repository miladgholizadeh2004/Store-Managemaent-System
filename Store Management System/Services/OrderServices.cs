using Store_Management_System.IServices;
using Store_Management_System.Model;
using System.ComponentModel.DataAnnotations;

namespace Store_Management_System.Services
{
    internal class OrderServices : IOrderServices
    {
        List<Order> orders; // لیست سفاشرشات

        public OrderServices()
        {
            orders = JsonStorage.Load<Order>("Order.json"); // سفارشات قبلی رو از فایل می خونه
        }
        bool IOrderServices.AddOrder(Order order)
        {
            orders.Add(order); // اضافه کردن سفارش
            JsonStorage.Save("Order.json", orders); // سیو کردن سفارش در فایل 
            return true;
        }

        bool IOrderServices.EditOrder<T>(T value, string productname, int quantity) // ادیت زدن سفارش
        {
           foreach(var item in orders)
            {
                if(value is int id) // جست و جو با  id
                {
                    if(item.ProductId == id)
                    {
                        item.ProductName = productname;
                        item.Quantity = quantity;
                        JsonStorage.Save("Order.json", orders);
                        return true;
                    }
                }
                else if(value is string name) // جست و جو با نام
                {
                    if(item.ProductName == name)
                    {
                        item.ProductName=name;
                        item.Quantity=quantity;
                        JsonStorage.Save("Order.json", orders);
                        return true;
                    }
                }
            }
            return false;
        }

        bool IOrderServices.RemoveOrder<T>(T value) // خذف سفارش
        {
            Order? order = null;

            if(value is int id)
            {
                order = orders.Find(r => r.ProductId == id);
            }
            else if (value is string name)
            {
                order = orders.Find(r => r.ProductName.Equals(name,StringComparison.OrdinalIgnoreCase));
            }
            if(order == null)
            {
                return false;
            }
            orders.Remove(order);
            JsonStorage.Save("Order.json", orders);
            return true;
        }

        void IOrderServices.ShowCustomerOrder(int userId) // نمایش تمام سفارشات یک مشتری
        {
            var customerOrders = orders.Where(o => o.UserId == userId).ToList();


            foreach (var item in customerOrders)
            {
                if (item != null)
                {
                    Console.WriteLine(
                        $"Order ID: {item.ProductId} | " +
                        $"Product: {item.ProductName} | " +
                        $"Unit Price: {item.UnitPrice} | " +
                        $"Quantity: {item.Quantity} | " +
                        $"Total: {item.TotalPrice}");

                    Console.WriteLine("----------------------------------------");
                }
                else
                {
                    Console.WriteLine("You have no orders yet.");
                    return;
                }
            }
        }
    }
}
