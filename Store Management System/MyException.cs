using System.Xml.Serialization;

namespace Store_Management_System
{
    public class MyException : Exception
    {

        public void Exists()
        {
            Console.WriteLine("Product with this ID already exists!");
        }

        public void Stock()
        {
            Console.WriteLine("Not enough stock!");
        }
        public void ProductNotFoundException(Product product)
        {

        }
        public void InsufficientStockException()
        {

        }
        public void DuplicateProductException()
        {

        }


    }
}
