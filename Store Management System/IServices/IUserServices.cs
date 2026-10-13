using Store_Management_System.Model;

namespace Store_Management_System.IServices
{
    internal interface IUserServices
    {
       bool AddUser (User user);
       bool RemoveUser<T> (T value);

    }
}
