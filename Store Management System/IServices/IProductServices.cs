using Store_Management_System.Model;

namespace Store_Management_System.IServices
{
    public delegate void ProductHandler(Product product);
    public interface IProductServices
    {
        ProductHandler productAdded { get; set; }
        ProductHandler productRemoved { get; set; }
        ProductHandler productBuy { get; set; }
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
