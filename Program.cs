using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int menu =1;
            Console.WriteLine("Hello our dear customer in my store, enjoy shopping\n");
            
            List<Product> products = new List<Product>
            {
              new PhysicalProduct(0.2,"iphone x","11111",18000,5 ) ,
              new PhysicalProduct(0.1,"iphone 15","22222",50000,4 ) ,
              new PhysicalProduct(0.05,"headphone","33333",800 ,8) ,
              new PhysicalProduct(0.2,"apple watch","44444",10000,10 ) ,
              new DigitalProduct("https://www.cvedhjbjs.com","c# programming basics book","55555",300,20),
              new DigitalProduct("https://www.ecbjdn.com","learn OOP book","66666",500,15),
              new DigitalProduct("https://www.mxsajnfl.com","c++ fundamentals book","77777",350,25),
            };

            ShoppingCart cart = new ShoppingCart( products);
            
            while (menu>0 && menu < 4)  
                {
                Console.WriteLine("menu : \n -All Product (enter 1) \n -Add To Cart (enter 2) \n -View My Cart (enter 3) \n -Exit (enter 4) ");
                menu = int.Parse(Console.ReadLine());

                switch (menu)
                {
                    case 1:
                        Console.WriteLine("here is our product: \n");
                        foreach (Product product in products)
                        {
                            product.GetProductDetails();
                        }
                        break;
                    case 2:
                        cart.AddToCart();

                        break;
                    case 3:
                        cart.ViewCart();
                        break;
                    default:
                        break;
                }
                

                
            }
            

        }
    }
}
