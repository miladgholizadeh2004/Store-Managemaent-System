namespace Store_Management_System
{
    public class ProductServices
    {
        List<Product> products = new List<Product>();
        private bool Add(Product product)
        {
            foreach (var item in products)
            {
                if (product.Id == item.Id)
                    return false;
            }
            products.Add(product);
            return true;
        }
        private bool Remove<T>(T value)
        {
            foreach (var item in products)
            {
                if (value is int index)
                {
                    if (item.Id == index)
                        products.Remove(item);
                    return true;
                }
                if (value is string idnex1)
                {
                    if (item.Name == idnex1)
                    {
                        products.Remove(item);
                        return true;
                    }
                }
            }
            return false;
        }
        private Product Find<T>(T value)
        {
            foreach (var item in products)
            {
                if (value is int index)
                {
                    if (item.Id == index)
                        return item;
                }
                if (value is string idnex1)
                {
                    if (item.Name == idnex1)
                    {
                        return item;
                    }
                }
            }
            return null;
        }
        public bool Edit<T>(T value, string name, double price, int Stock, string category)
        {
            foreach (var item in products)
            {
                if (value is int index)
                {
                    if (item.Id == index)
                    {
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
        public void ShowAll()
        {
            foreach(var item in products)
            {
                Console.WriteLine($"Name : {item.Name} | Price : {item.Price} | Stock : {item.Stock} | Category : {item.Category}");
            }
        }

    }
}
