using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce
{
    internal class DigitalProduct: Product
    {
        public string DownloadUrl { get; private set; }

        public DigitalProduct(string downloadUrl, string name, string id, double price , int quantity) : base(name, id, price,quantity)
        {
            this.DownloadUrl = downloadUrl;
        }

        public override void GetProductDetails()
        {
            Console.WriteLine($" Name :{this.Name}: \n Price:{this.Price} \n Id : {this.Id} \n Url : {this.DownloadUrl} \n quantity : {this.Quantity}\n --------");
        }
    }
}
