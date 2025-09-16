using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce
{
    internal class PhysicalProduct:Product
    {
        public double WeightInKg  { get; private set; }

        public PhysicalProduct(double weightInKg , string name , string id , double price, int quantity) : base(name, id, price, quantity)
        {
            this.WeightInKg = weightInKg;
        }

        public override void GetProductDetails()
        {
            Console.WriteLine($" Name :{this.Name}: \n Price:{this.Price} \n Id : {this.Id} \n Weight in kg {this.WeightInKg} \n quantity : {this.Quantity}\n --------");
        }
    }
}
