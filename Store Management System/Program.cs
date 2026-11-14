using Store_Management_System;
using Store_Management_System.IServices;
using Store_Management_System.Model;
using Store_Management_System.Services;
using System;
using System.Data;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;
using System.Security.Authentication;
IOrderServices order = new OrderServices();
IProductServices productServices = new ProductServices();
ICustomerServices customer = new CustomerServices();
productServices.productAdded += ProductAdded1;
productServices.productRemoved += ProductRemoved1;
productServices.productBuy += ProductBuy1;

Customer? currentCustomer = null;

while (true)
{
    Console.Clear();
    Console.WriteLine("====================================");
    Console.WriteLine("       Stroe Managmant System       ");
    Console.WriteLine("====================================");
    Console.WriteLine($"Total Customers : {customer.Count}");
    Console.WriteLine("1. Admin Login");
    Console.WriteLine("2. Customer Register +");
    Console.WriteLine("3. Customer Login");
    Console.WriteLine("0. Exit");

    Console.WriteLine();
    Console.Write("Selected an Optione : ");

    var select = Console.ReadLine();
    Console.Clear();
    switch (select)
    {
        case "1":
            {
                bool adminarea = true;
                while (adminarea)
                {
                    try
                    {
                        Console.Clear();
                        Console.WriteLine("==================================");
                        Console.WriteLine("            Admin Panel           ");
                        Console.WriteLine("==================================");
                        Console.WriteLine($"Total Products : {productServices.Count()}");
                        Console.WriteLine("-------------------------------------------");
                        Console.WriteLine("1. Add Prodact");
                        Console.WriteLine("2. Edit Prodact");
                        Console.WriteLine("3. Remove Prodact");
                        Console.WriteLine("4. Find Prodact");
                        Console.WriteLine("5. Show All Prodact");
                        Console.WriteLine("6. Increase Stock");
                        Console.WriteLine("7. Logout");
                        Console.WriteLine("8. ShowAllCustomer");
                        Console.WriteLine("0. Exit");
                        Console.WriteLine();
                        Console.Write("Select Item : ");
                        int item = int.Parse(Console.ReadLine());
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
                                    string? name = Console.ReadLine();
                                    Console.Write("Price : ");
                                    int praice = int.Parse(Console.ReadLine());
                                    Console.Write("Stock : ");
                                    int stock = int.Parse(Console.ReadLine());
                                    Console.Write("Category : ");
                                    string? category = Console.ReadLine();
                                    Product product = new Product() { Id = id, Name = name, Price = praice, Stock = stock, Category = category };
                                    if (productServices.Add(product) == true)
                                    {
                                        continue1();
                                        continue;
                                    }
                                    else
                                    {
                                        Console.WriteLine("The entered ID is already in use; please enter a different ID.");
                                        Console.WriteLine("Press eny key to continue...");
                                        Console.ReadKey();
                                        continue;
                                    }


                                }

                            case 2:
                                {
                                    Console.WriteLine("==== Edit Prodact ====");
                                    Console.WriteLine();
                                    Console.Write("Please Input Prodact Name or Product ID : ");
                                    string value = Console.ReadLine().Trim();

                                    if (int.TryParse(value, out int id1))
                                    {
                                        DisPaly<int>(id1, out int newid1, out string name1, out int price1, out int stock1, out string category1);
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
                                    string value = Console.ReadLine().Trim();

                                    if (int.TryParse(value, out int id1))
                                    {
                                        if (productServices.Remove<int>(id1) == true)
                                        {

                                            continue1();
                                            continue;
                                        }
                                        else if (productServices.Remove<string>(value) == true)
                                        {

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
                                        if (result != null)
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
                            case 6:
                                {
                                    Console.WriteLine("==== IncreaseStock ==== ");
                                    Console.WriteLine();
                                    Console.Write($"Please Input Prodact Name or Product ID : ");
                                    var value = Console.ReadLine();
                                    if (int.TryParse(value.Trim(), out int id))
                                    {
                                        var result2 = productServices.Find<int>(id);
                                        if (result2 != null)
                                        {
                                            Console.WriteLine($"ID : {result2.Id} | Name : {result2.Name} | Stock : {result2.Stock}");
                                            Console.WriteLine("-----------------------------------------------------------------");
                                            Console.Write($"Enter the quantity of the item you wish to add to product {result2.Name}: ");
                                            if (int.TryParse(Console.ReadLine().Trim(), out int scount))
                                            {
                                                var result1 = productServices.IncreaseStock(id, scount);
                                                if (result1 == true)
                                                {
                                                    Console.WriteLine("The product was successfully added.");
                                                    continue1();
                                                    continue;
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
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

                                }
                                break;
                            case 7:
                                adminarea = false;
                                break;

                            case 8:
                                {
                                    Console.WriteLine("==== All Customres =====");
                                    customer.AllCustomer();

                                    continue1();
                                    continue;
                                    
                                }
                                break;
                            case 0:
                                {

                                }
                                break;
                            default:
                                {
                                    throw new MyException();
                                }

                        }

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine("Press eny Key to continue...");
                        Console.ReadKey();
                    }
                }
            }
            break;
        case "2":
            {
                Console.WriteLine("==================================");
                Console.WriteLine("        CUSTOMER RIGESTER         ");
                Console.WriteLine("=================================="); // xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
                Console.WriteLine();
                Console.Write("Name : ");
                string name = Console.ReadLine().Trim();
                Console.Write("UserName : ");
                string username = Console.ReadLine();
                Console.Write("PassWord : ");
                string password = Console.ReadLine();
                if(string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("All fields are required.");
                    continue1();
                    break;
                }
                Customer customer1 = new Customer()
                {
                    Name = name,
                    Username = username,
                    Password = password
                };
                if(customer.Register(customer1))
                {
                    Console.WriteLine("Registration successful!");
                    Console.WriteLine($"Your Custmoer ID : {customer1.CustomerId}");
                }
                else
                {
                    Console.WriteLine("This username is already registered.");
                }
                continue1();
                continue;
            }
           
        case "3":
            {
                Console.WriteLine("==== Customer Login ====");

                Console.Write("Username: ");
                string username = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                currentCustomer = customer.Login(username, password);
                
                if (currentCustomer == null)
                {
                    Console.WriteLine("Invalid username or password.");
                    continue1();
                    continue;
                }
                Console.Clear();
                bool outwhile = true;
                int resultx =  customer.CustomerId(currentCustomer.Username);
                    Console.WriteLine($"Welcome, {currentCustomer.Name} Your Id is : {resultx}!");
                while (outwhile)
                {
                    Console.WriteLine("==================================");
                    Console.WriteLine("           CUSTOMER PANEL         ");
                    Console.WriteLine("==================================");
                    Console.WriteLine();
                    Console.WriteLine("1. Show All Products");
                    Console.WriteLine("2. Find Product");
                    Console.WriteLine("3. Buy Product");
                    Console.WriteLine("4. My Order");
                    Console.WriteLine("5. Deleted Account");
                    Console.WriteLine("0. Logout");
                    Console.WriteLine();
                    Console.Write("Selected Item : ");

                    var result = Console.ReadLine();
                    Console.Clear();
                    switch (result)
                    {
                        case "1":
                            {
                                Console.WriteLine("==== All Products ====");
                                Console.WriteLine();
                                productServices.ShowAll();
                                continue1();
                                continue;
                            }
                        case "2":
                            {
                                
                                Console.WriteLine("==== Find Product ====");
                                Console.WriteLine();
                                Console.Write($"Please Input Prodact Name or Product ID : ");
                                string value = Console.ReadLine().Trim();
                                if (int.TryParse(value, out int id1))
                                {
                                    var result1 = productServices.Find<int>(id1);
                                    if (result1 != null)
                                    {
                                        Console.WriteLine($"Id : {result1.Id} | Name : {result1.Name} Price : {result1.Price} | Stock : {result1.Stock} | Category : {result1.Category}");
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
                                else
                                {
                                   var result2 = productServices.Find<string>(value);
                                    if(result2 != null)
                                    {
                                        Console.WriteLine($"Id : {result2.Id} | Name : {result2.Name} Price : {result2.Price} | Stock : {result2.Stock} | Category : {result2.Category}");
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
                        case "3":
                            {
                                Console.WriteLine("==== Buy Product ====");
                                Console.WriteLine();
                                Console.Write("Please Input Name Product : ");
                                string name = Console.ReadLine();
                                var result1 = productServices.Find<string>(name);
                                if (result1 != null)
                                {
                                    Console.WriteLine($"Name : {result1.Name} | Price : {result1.Price} | Stock : {result1.Stock}");
                                    Console.WriteLine("------------------------------------------------------------------------");
                                    Console.Write($"Please enter the quantity of product {name} : ");
                                    if (int.TryParse(Console.ReadLine(), out int count))
                                    {
                                        Console.WriteLine($"The price of product {name} is {count} times {result1.Price * count}; are you sure about your purchase? (1.Yes 2.No)");
                                        if (int.TryParse(Console.ReadLine(), out int value))
                                        {
                                            if (value == 1 && productServices.DecreaseStock(name, count) == true)
                                            {
                                                Order order1 = new Order(resultx, result1.Id, result1.Name, result1.Price, count);

                                                order.AddOrder(order1);
                                                Console.WriteLine("The product was purchased.");
                                                continue1();
                                                continue;
                                            }
                                            continue1();
                                            continue;
                                        }

                                    }
                                    else if(result == null)
                                    {
                                        Console.WriteLine("Your inpur is not Valid!");
                                        continue1();
                                        continue;
                                    }
                                }
                            }
                            break;
                        case "4":
                            {
                                Console.WriteLine("===== MyOrder =====");
                                order.ShowCustomerOrder(currentCustomer.CustomerId);
                                continue1();
                                continue;

                            }

                        case "5":
                            {
                                Console.Write("Are you Sure Deleted Account?(1.yes , 2.No) : ");
                                if(int.TryParse(Console.ReadLine(),out int result1))
                                {
                                    if(result1 == 1)
                                    {
                                        customer.DeletedAccount(resultx, currentCustomer.Name);
                                        Console.WriteLine("Your Account is Deleted!");
                                        break;
                                    }
                                    continue1();
                                    continue;
                                }
                                
                            }
                            break;
                        case "0":
                            outwhile = false;
                            break;
                    }
                }
            }
            break;
        case "0":
            {

            }
            return;
        default:
            {

            }
            continue;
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
static void ProductAdded1(Product product)
{
    Console.WriteLine($"Product {product.Name} was added successfully!");
}
static void ProductRemoved1(Product product)
{
    Console.WriteLine($"Product {product.Name} was Removed successfully!");
}
static void ProductBuy1(Product product)
{
    Console.WriteLine($"Product {product.Name} was Removed successfully!");
}