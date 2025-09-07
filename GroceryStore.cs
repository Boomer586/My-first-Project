using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gadget_Store_System
{
    class Gadget
    {
        string brand;
        string model;
        int price;

        public Gadget(string brand, string model, int price)
        {
            this.brand = brand;
            this.model = model;
            this.price = price;
        }

        static void Main(string[] args)
        {
            Gadget gad1 = new Gadget("Apple, ", "iPhone 14, ", 59990);
            Gadget gad2 = new Gadget("Samsung, ", "Galaxy S23, ", 52990);
            Gadget gad3 = new Gadget("Xiaomi, ", "Redmi Note 12, ",  12990);

            Console.WriteLine("Available Gadgets in Store:");
            Console.WriteLine("Brand: " + gad1.brand + "Model: " + gad1.model +"Price: " + gad1.price);
            Console.WriteLine("Brand: " + gad2.brand + "Model: " + gad2.model +"Price: " + gad2.price);
            Console.WriteLine("Brand: " + gad3.brand + "Model: " + gad3.model +"Price: " + gad3.price);
        }
    }
}
