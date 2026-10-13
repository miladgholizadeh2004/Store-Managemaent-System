using Store_Management_System.IServices;
using Store_Management_System.Model;

namespace Store_Management_System.Services
{
    public class UserServices  : IUserServices
    {
        List<User> users = new List<User>();

        bool IUserServices.AddUser(User user)
        {
            foreach(var userr in users)
            {
                if(userr == null)
                {
                    users.Add(user);
                    return true;
                }
            }
            return false;
        }

        bool IUserServices.RemoveUser<T>(T value)
        {
            User userr = null;

            if (value is int id)
            {
                userr = users.Find(r => r.Id == id);
            }
            else if(value is string name)
            {
                userr = users.Find(r => r.Username == name);
            }
            if(userr == null)
            {
                return false;
            }
            users.Remove(userr);
            return true;
        }
    }

}
