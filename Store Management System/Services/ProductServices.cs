using Store_Management_System.IServices;
using Store_Management_System.Model;
using System.Collections.Concurrent;

namespace Store_Management_System.Services
{
    public class ProductServices : IProductServices
    {
       
        IOrderServices OrderServices = new OrderServices();
        public ProductHandler productAdded { get; set; }
        public ProductHandler productRemoved { get; set; }
        public ProductHandler productBuy { get; set; }
        List<Product> products;

        public ProductServices()
        {
            products = JsonStorage.Load<Product>("products.json");
        }

        bool IProductServices.Add(Product product)
        {
            foreach (var item in products)
            {
                if (item.Id == product.Id)
                    return false;
            }
            products.Add(product);
            JsonStorage.Save("products.json", products);
            productAdded?.Invoke(product);
            return true;
        }
        bool IProductServices.Remove<T>(T value)
        {
            Product product = null;
            if (value is int id)
            {
                product = products.Find(r => r.Id == id);
            }
            else if (value is string name)
            {
                product = products.Find(r => r.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
            }
            if (product == null)
            {
                return false;
            }
            products.Remove(product);
            JsonStorage.Save("products.json", products);
            return true;
        }
        Product IProductServices.Find<T>(T value)
        {
            if (value is int id)
            {
                return products.Find(f => f.Id == id);
            }
            if (value is string name)
            {
                return products.Find(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            }
            return null;
        }
        bool IProductServices.Edit<T>(T value, int id, string name, double price, int Stock, string category)
        {
            foreach (var item in products)
            {
                if (value is int index)
                {
                    if (item.Id == index)
                    {
                        if (item.Id == id)
                            return false;
                        item.Id = id;
                        item.Name = name;
                        item.Price = price;
                        item.Stock = Stock;
                        item.Category = category;
                        JsonStorage.Save("products.json", products);

                        return true;
                    }
                }
                if (value is string idnex1)
                {
                    if (item.Name == idnex1)
                    {
                        if (item.Id == id)
                            return false;
                        item.Id = id;
                        item.Name = name;
                        item.Price = price;
                        item.Stock = Stock;
                        item.Category = category;
                        JsonStorage.Save("products.json", products);

                        return true;
                    }
                }
            }
            return false;
        }
        void IProductServices.ShowAll()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("The product is not available!");
            }

            int count = 1;
            if (products != null)
            {
                foreach (var item in products)
                {
                    Console.WriteLine($"{count}. Name : {item.Name} | Price : {item.Price} | Stock : {item.Stock} | Category : {item.Category}");
                    Console.WriteLine();
                    count++;
                }
            }

        }
        bool IProductServices.IncreaseStock<T>(T value, int count)
        {
            Product product = null;

            if (value is int id)
            {
                product = products.Find(p => p.Id == id);
            }
            else if (value is string name)
            {
                product = products.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            }

            if (product == null)
            {
                return false;
            }

            product.Stock += count;
            JsonStorage.Save("products.json", products);

            return true;
        }
        bool IProductServices.DecreaseStock(string name, int count)
        {
            var product = products.Find(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (product == null || count <= 0 || product.Stock < count)
                return false;

            product.Stock -= count;
            JsonStorage.Save("products.json", products);

            productBuy?.Invoke(product);
            return true;
        }

        public int Count()
        {
            return products.Count;
        }
    }
}
