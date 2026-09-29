using Store_Management_System;
using System;
using System.Data;
using System.Security.Authentication;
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
                   if(productServices.Add(product) == true)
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
                    Console.Write("Please Input Prodact Name or Product ID : ");
                    string value = Console.ReadLine();

                        if (int.TryParse(value, out int id1)) 
                        {
                            DisPaly<int>(id1, out int newid1, out string name1,out int price1, out int stock1, out string category1);
                            Console.WriteLine("Press eny key to continue...");
                            Console.ReadKey();
                            continue;
                        }
                        DisPaly<string>(value, out int newid, out string name, out int price, out int stock, out string category);
                        continue1();
                        continue;

                }
                break;
            case 3:
                {
                    Console.WriteLine("==== Remove Prodact ====");
                    Console.WriteLine();
                    Console.Write("Please Input Prodact Name or Product ID : ");
                    string value = Console.ReadLine();

                    if(int.TryParse(value, out int id1))
                    {
                        if(productServices.Remove<int>(id1) == true)
                        {
                            Console.WriteLine("Product Removed!");
                            continue1();
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("The entered ID or name does not exist.");
                            continue1();
                            continue;
                        }
                    }
                }
                break;
            case 4:
                {
                    Console.WriteLine("==== Find Product ====");
                    Console.WriteLine();
                    Console.Write($"Please Input Prodact Name or Product ID : ");
                    string value = Console.ReadLine();  
                    if (int.TryParse(value, out int id1))
                    {
                        var result = productServices.Find<int>(id1);
                        if(result != null)
                        {
                            Console.WriteLine($"Id : {result.Id} | Name : {result.Name} Price : {result.Price} | Stock : {result.Stock} | Category : {result.Category}");
                            Console.WriteLine();
                            continue1();
                            continue;
                        }
                        else
                        {
                            Console.WriteLine("The product you are looking for was not found!");
                            continue1();
                            continue;
                        }
                    }

                }
                break;
            case 5:
                {
                    Console.WriteLine("==== All Products ====");
                    Console.WriteLine();
                    productServices.ShowAll();
                    continue1();
                    continue;
                }
                break;
            case 6:
                {
                    Console.WriteLine("==== Buy Product ====");
                    Console.WriteLine();
                    Console.Write("Please Input Name Product : ");
                    string name = Console.ReadLine();
                    var result = productServices.Find<string>(name);
                    if(result != null)
                    {
                        Console.WriteLine($"Name : {result.Name} | Price : {result.Price} | Stock : {result.Stock}");
                        Console.WriteLine("------------------------------------------------------------------------");
                        Console.Write($"Please enter the quantity of product {name} : ");
                        if(int.TryParse(Console.ReadLine(),out int count))
                        {
                            Console.WriteLine($"The price of product {name} is {count} times {result.Price * count}; are you sure about your purchase? (1.Yes 2.No)");
                            if (int.TryParse(Console.ReadLine(),out int value))
                            {
                                if(value == 1 && productServices.DecreaseStock(name,count) == true)
                                {
                                    Console.WriteLine("The product was purchased.");
                                    continue1();
                                    continue;
                                }
                                continue1();
                                continue;
                            }

                        }    
                    }
                }
                break;
            case 7:
                {
                    Console.WriteLine("==== IncreaseStock ==== ");
                    Console.WriteLine();
                    Console.Write($"Please Input Prodact Name or Product ID : ");
                    var value = Console.ReadLine();
                    if(int.TryParse(Console.ReadLine(),out int id))
                    {
                        var result2 = productServices.Find<int>(id);
                        if(result2 != null)
                        {
                            Console.WriteLine($"ID : {result2.Id} | Name : {result2.Name} | Stock : {result2.Stock}");
                            Console.WriteLine("-----------------------------------------------------------------");
                            Console.Write($"Enter the quantity of the item you wish to add to product {result2.Name}: ");
                            if(int.TryParse(Console.ReadLine(),out int scount))
                            {
                                var result1 = productServices.IncreaseStock(id,scount);
                                if(result1 == true)
                                {
                                    Console.WriteLine("The product was successfully added.");
                                    continue1();
                                    continue;
                                }
                            }
                        }
                    }
                    var result = productServices.Find<string>(value);
                    if (result != null)
                    {
                        Console.WriteLine($"ID : {result.Id} | Name : {result.Name} | Stock : {result.Stock}");
                        Console.WriteLine("-----------------------------------------------------------------");
                        Console.Write($"Enter the quantity of the item you wish to add to product {result.Name}: ");
                        if (int.TryParse(Console.ReadLine(), out int scount))
                        {
                            var result1 = productServices.IncreaseStock(value, scount);
                            if (result1 == true)
                            {
                                Console.WriteLine("The product was successfully added.");
                                continue1();
                                continue;
                            }
                        }
                    }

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
 void DisPaly<T>(T value,out int newid,out string name , out int price, out int stock ,  out string category)
 {
    Product result = productServices.Find<T>(value);
    if (result != null)
    {
        Console.WriteLine($"ID : {result.Id} | Name : {result.Name} | Price : {result.Price} | Stock : {result.Stock} | Category : {result.Category}");
        Console.WriteLine("----------------------------------------");
        Console.Write("NewId : ");
        newid = int.Parse(Console.ReadLine());
        Console.Write("NewName : ");
        name = Console.ReadLine();
        Console.Write("NewPrice :");
        price = int.Parse(Console.ReadLine());
        Console.Write("Stcok :");
        stock = int.Parse(Console.ReadLine());
        Console.Write("Category :");
        category = Console.ReadLine();
        if (productServices.Edit<T>(value, newid, name, price, stock, category) == true)
        {
            Console.WriteLine("Prodact Edited!");
        }
        else
        {
            Console.WriteLine("The entered ID is already in use; please enter a different ID.");
        }
    }
    Console.WriteLine("Your inpur is not Valid!");
    newid = 0;
    name = "";
    price = 0;
    stock = 0;
    category = "";
 }
static void continue1()
{
    Console.WriteLine("Press eny key to continue...");
    Console.ReadKey();
}