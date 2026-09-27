using Store_Management_System;
using System;
ProductServices productServices = new ProductServices();
while (true)
{
    try
    {
        Console.Clear();
        Console.WriteLine("==== Store Management System ====");
        Console.WriteLine($"total prodact : {productServices.products.Count}");
        Console.WriteLine("----------------------------------");
        Console.WriteLine("1. Add Prodact");
        Console.WriteLine("2. Edit Prodact");
        Console.WriteLine("3. Remove Prodact");
        Console.WriteLine("4. Find Prodact");
        Console.WriteLine("5. Show All Prodact");
        Console.WriteLine("6. Buy Prodact");
        Console.WriteLine("7. Increase Stock");
        Console.WriteLine();
        Console.Write("Select Item : ");
        int item =int.Parse(Console.ReadLine());
        Console.Clear();

        switch (item)
        {
            case 1:
                {
                    Console.WriteLine("==== Add Prodact ====");
                    Console.WriteLine();
                    Console.Write("Id : ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Name : ");
                    string name = Console.ReadLine();
                    Console.Write("Price : ");
                    int praice = int.Parse(Console.ReadLine());
                    Console.Write("Stock : ");
                    int stock = int.Parse(Console.ReadLine());
                    Console.Write("Category : ");
                    string category = Console.ReadLine();
                    Product product = new Product() {Id = id , Name = name , Price = praice , Stock = stock , Category = category };
                   if( productServices.Add(product) == true)
                        Console.WriteLine("Prodact Added!");
                   else
                    {
                        Console.WriteLine("The entered ID is already in use; please enter a different ID.");
                        Console.WriteLine("Press eny key to continue...");
                        Console.ReadKey();
                        continue;
                    }


                }
                break;
            case 2:
                {
                    Console.WriteLine("==== Edit Prodact ====");
                    Console.WriteLine();
                    Console.WriteLine("Please Inpur Prodact Name or Product ID : ");
                    string value = Console.ReadLine();
                    {
                        if (int.TryParse(value, out int id))
                        {
                              Product result = productServices.Find<int>(id);
                            if (result != null)
                                Console.WriteLine($"Name : {result.Name} | Price : {result.Price} | Stock : {result.Stock} | Category : {result.Category}");
                            Console.WriteLine("----------------------------------------");
                            Console.WriteLine("NewId : ");
                            var newid = int.Parse(Console.ReadLine());
                            Console.Write("NewName : ");
                            var name = Console.ReadLine();
                            Console.Write("NewPrice :");
                            var price = int.Parse(Console.ReadLine());
                            Console.Write("Stcok :");
                            var stock = int.Parse(Console.ReadLine());
                            Console.Write("Category :");
                            var category = Console.ReadLine();
                            if(productServices.Edit<int>(id,newid,name,price,stock,category) == true)
                                 Console.WriteLine("Prodact Edited!");
                            Console.WriteLine("The entered ID is already in use; please enter a different ID.");
                            Console.WriteLine("Press eny key to continue...");
                            Console.ReadKey();
                            continue;
                        }
                        Product result = productServices.Find<string>(value);
                        if (result != null)
                            Console.WriteLine($"Name : {result.Name} | Price : {result.Price} | Stock : {result.Stock} | Category : {result.Category}");
                        Console.WriteLine("----------------------------------------");
                        Console.WriteLine("NewId : ");
                        var newid = int.Parse(Console.ReadLine());
                        Console.Write("NewName : ");
                        var name = Console.ReadLine();
                        Console.Write("NewPrice :");
                        var price = int.Parse(Console.ReadLine());
                        Console.Write("Stcok :");
                        var stock = int.Parse(Console.ReadLine());
                        Console.Write("Category :");
                        var category = Console.ReadLine();
                        if (productServices.Edit<int>(id, newid, name, price, stock, category) == true)
                            Console.WriteLine("Prodact Edited!");
                        Console.WriteLine("The entered ID is already in use; please enter a different ID.");
                        Console.WriteLine("Press eny key to continue...");
                        Console.ReadKey();
                        continue;


                    }
                }
                break;
            case 3:
                {
                    Console.WriteLine("==== Remove Prodact ====");
                    Console.WriteLine();
                    Console.WriteLine();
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
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
        Console.WriteLine("Press eny Key to continue...");
        Console.ReadKey();
    }
}
