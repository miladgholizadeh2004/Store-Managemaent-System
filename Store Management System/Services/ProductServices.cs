using Store_Management_System.IServices;
using Store_Management_System.Model;

namespace Store_Management_System.Services
{
    public class ProductServices : IProductServices
    {
        public ProductHandler productAdded { get; set; }
        public ProductHandler productRemoved { get; set; }
        public ProductHandler productBuy { get; set; }
        List<Product> products = new List<Product>();

        bool IProductServices.Add(Product product)
        {
            foreach (var item in products)
            {
                if (item.Id == product.Id)
                    return false;
            }
            products.Add(product);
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
                product = products.Find(r => r.Name == name);
            }
            if (product == null)
            {
                return false;
            }
            products.Remove(product);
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
                return products.Find(f => f.Name == name);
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
                product = products.Find(p => p.Name == name);
            }

            if (product == null)
            {
                return false;
            }

            product.Stock += count;
            return true;
        }
        bool IProductServices.DecreaseStock(string name, int count)
        {
            Product product = null;

            product = products.Find(d => d.Name == name);

            if (product == null)
            {
                return false;
            }
            product.Stock -= count;
            return true;
        }

        public int Count()
        {
            return products.Count;
        }
    }
}
