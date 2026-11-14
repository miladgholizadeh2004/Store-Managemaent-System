using Store_Management_System.IServices;
using Store_Management_System.Model;
using System.Reflection.Metadata.Ecma335;

namespace Store_Management_System.Services
{
    public class CustomerServices : ICustomerServices
    {
        List<Customer> customers;
        public static int NexsId = 1;

        public CustomerServices()
        {
            customers = JsonStorage.Load<Customer>("customers.json");
        }

        Customer ICustomerServices.Login(string username, string password)
        {

            var result = customers.Find(c => c.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && c.Password == password);
            if (result != null)
            {
                return result;
            }
            return null;
        }

        bool ICustomerServices.Register(Customer customer)
        {
            if (customers.Any(c => c.Username.Equals(customer.Username, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }
            customer.CustomerId = NexsId++;
            customers.Add(customer);
            JsonStorage.Save("customers.json", customers);
            return true;
        }
        public bool DeletedAccount(int customerid, string username)
        {
            var result = customers.Find(d => d.Username == username && d.CustomerId == customerid);
            if (result != null)
            {
                customers.Remove(result);
                JsonStorage.Save("customer.json", customers);
                return true;
            }
            JsonStorage.Save("customer.json", customers);
            return false;
        }

        public int CustomerId(string username)
        {
            var result = customers.Find(x => x.Username == username);
            if(result != null)
            {
                return result.CustomerId;
            }
            return 0;
        }

        public void AllCustomer()
        {
            int count = 1;
            foreach(var item in customers)
            {
                Console.WriteLine($"{count}. CustomerId : {item.CustomerId} | Name : {item.Name} | Username : {item.Username}");
                count++;
            }
        }

        int ICustomerServices.Count => customers.Count;
    }
}
