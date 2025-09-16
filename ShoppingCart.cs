using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce
{
    internal class ShoppingCart
    {
        public int Quantity { get; set; }
        public string Id { get; set; }

        private List<Product> Myproducts = new List<Product>();

        public List<Product> AllProduct = new List<Product>();
        public ShoppingCart(List<Product> allProduct)
        {
            this.AllProduct = allProduct;
        }

        public void ViewCart()
        {
            double sum = 0;
            foreach(var item in Myproducts)
            {
                item.GetProductDetails();
                sum += (item.Price * item.Quantity);
            }
            Console.WriteLine($"The Total Price = {sum}");
        }
        public void AddToCart()
        {
            Console.WriteLine("Please enter the product id : ");
            Id = Console.ReadLine();

            foreach (Product item in AllProduct)
            {

                if (item.Id == Id && item.Quantity > 0)
                {
                    Console.WriteLine($"How many '{item.Name}' would you like to add ? ");
                    Quantity = int.Parse(Console.ReadLine());
                    if (Quantity <= item.Quantity)
                    {
                        if (item is PhysicalProduct physical)
                        {
                            PhysicalProduct myproduct = new PhysicalProduct(
                                physical.WeightInKg,
                                physical.Name,
                                physical.Id,
                                physical.Price,
                                Quantity
                            );

                            Myproducts.Add(myproduct);
                        }
                        else if(item is DigitalProduct digital)
                        {
                            DigitalProduct myproduct = new DigitalProduct(
                                digital.DownloadUrl,
                                digital.Name,
                                digital.Id,
                                digital.Price,
                                Quantity
                            );

                            Myproducts.Add(myproduct);
                        }
                        item.Quantity -= Quantity;
                    }
                    else
                    {
                        Console.WriteLine($"sorry ,The quantity of '{item.Name}' is {item.Quantity} . ");
                    }
                }
                else if (item.Id != Id)
                {
                    if (item == AllProduct[AllProduct.Count - 1])
                    {
                        Console.WriteLine("invalid id");
                    }
                    else
                    {
                        continue;
                    }
                }
                else if (item.Quantity < 0 )
                {
                    Console.WriteLine($"sorry ,'{item.Name}' is out of stock.");
                }
                else
                {
                    Console.WriteLine("invalid input ");
                }
                break;
            }
        }


    }
}
