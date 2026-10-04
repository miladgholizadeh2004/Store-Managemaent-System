namespace Store_Management_System
{
    public interface IProductServices
    {
        bool Add(Product product);
        bool Remove<T>(T value);
        Product Find<T>(T value);
        bool Edit<T>(T value, int id, string name, double price, int Stock, string category);
        void ShowAll();
        bool IncreaseStock<T>(T value, int count);
        bool DecreaseStock(string name, int count);
        int Count();

    }
}
