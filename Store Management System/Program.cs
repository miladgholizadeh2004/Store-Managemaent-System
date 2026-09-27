using Store_Management_System;
using System;

while (true)
{
    try
    {
        Console.WriteLine("==== Store Management System ====");
        Console.WriteLine("----------------------------------");
        Console.WriteLine("1. Add Prodact");
        Console.WriteLine("2. Edit Prodact");
        Console.WriteLine("3. Remove Prodact");
        Console.WriteLine("4. Find Prodact");
        Console.WriteLine("5. Show All Prodact");
        Console.WriteLine("6. Buy Prodact");
        Console.WriteLine("7. Increase Stock");
        Console.WriteLine();
        Console.WriteLine("Select Item :");
        int item =int.Parse(Console.ReadLine());

        switch (item)
        {
            case 1:
                {
                    Console.WriteLine("==== Add Prodact ====");
                    Console.WriteLine();
                    Console.Write("Id : ");
                   int id = int.Parse(Console.ReadLine());
                    Console.Write("Name : ");
                    Console.Write("Price : ");
                    Console.Write("Stock : ");
                    Console.Write("Category : ");
                }
                break;
            case 2:
                {

                }
                break;
            case 3:
                {

                }
                break;
            case 4:
                {

                }
                break;
            case 5:
                {

                }
                break;
            case 6:
                {

                }
                break;
            case 7:
                {

                }
                return;
            default:
                {
                    throw new MyException();
                }
                continue;

        }
      
    }
    catch (MyException ex)
    {
        Console.WriteLine(ex.Message);
    }
}
