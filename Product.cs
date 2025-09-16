using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce
{
    public abstract class Product
    {
        public string Name { get;  private set; }
        public string Id { get; private set; }
        public double Price { get; private set; }
        public int Quantity { get;  set; }

        public Product(string name , string id , double price, int quantity)
        {
            this.Name = name;
            this.Id = id;
            this.Price = price;
            this.Quantity = quantity;
        }

        public abstract void GetProductDetails();
    }
}
