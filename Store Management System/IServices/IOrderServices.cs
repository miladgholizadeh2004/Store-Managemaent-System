using Store_Management_System.Model;

namespace Store_Management_System.IServices
{
    public interface IOrderServices
    {
        bool AddOrder(Order order);
        bool RemoveOrder<T>(T value);
        bool EditOrder<T>(T value, string productname, int Quantity);
        void ShowCustomerOrder(int userId);
    }
}
