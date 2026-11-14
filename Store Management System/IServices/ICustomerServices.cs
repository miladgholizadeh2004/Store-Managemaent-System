using Store_Management_System.Model;

namespace Store_Management_System.IServices
{
    public interface ICustomerServices
    {
        bool Register(Customer customer);
        Customer Login(string username, string password);
        bool DeletedAccount(int customerid, string username);

        void AllCustomer();
        int CustomerId(string username);
        int Count {  get; }
    }
}
