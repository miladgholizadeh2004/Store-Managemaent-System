namespace Store_Management_System
{
    public class ProductServices : IProductServices
    {
        List<Product> products = new List<Product>();
        bool IProductServices.Add(Product product)
        {
            foreach (var item in products)
            {
                if (item.Id == product.Id)
                    return false;
            }
            products.Add(product);
            return true;
        }
        bool IProductServices.Remove<T>(T value)
        {  
            foreach (var item in products)
            {
                if (value is int index)
                {
                    if (item.Id == index)
                    {
                        products.Remove(item);
                        return true;
                    }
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
         Product IProductServices.Find<T>(T value)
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
        bool IProductServices.Edit<T>(T value,int id ,string name, double price, int Stock, string category)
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
           foreach( var item in products)
            {
                if(value is int index)
                {
                    if (item.Id == index)
                       item.Stock += count;
                    return true;
                }
                if (value is string idnex1)
                {
                    if (item.Name == idnex1)
                    {
                        item.Stock += count;
                        return true;
                    }
                }
            }
            return false;
        }
        bool IProductServices.DecreaseStock(string name, int count)
        {
            foreach(var item in products)
            {
                if(item.Name == name)
                {
                    item.Stock -= count;
                    return true;
                }
            }
            return false;
        }

        public int Count()
        {
            return products.Count;
        }
    }
}
