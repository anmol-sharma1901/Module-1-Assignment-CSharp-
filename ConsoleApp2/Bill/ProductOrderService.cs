using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Bill
{
    public class ProductOrderService
    {
        class Product
        {
            public string Name;
            public double Price;
            public int Quantity;
        }

        Product[] products = new Product[10];

        // Initialize products
        public void InitializeProducts()
        {
            for (int i = 0; i < 10; i++)
            {
                products[i] = new Product();
                products[i].Name = "Product" + (i + 1);
                products[i].Price = (i + 1) * 100;
                products[i].Quantity = 50;
            }
        }

        // Display all products
        public void DisplayProducts()
        {
            Console.WriteLine("No\tName\t\tPrice\tQty");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{i + 1}\t{products[i].Name}\t{products[i].Price}\t{products[i].Quantity}");
            }
        }

        // Place order and show bill
        public void PlaceOrder()
        {
            Console.Write("Enter product number: ");
            int choice = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Enter quantity: ");
            int orderQty = int.Parse(Console.ReadLine());

            if (orderQty <= products[choice].Quantity)
            {
                double bill = orderQty * products[choice].Price;
                products[choice].Quantity -= orderQty;

                Console.WriteLine("\n--- Bill Details ---");
                Console.WriteLine("Product Name: " + products[choice].Name);
                Console.WriteLine("Quantity: " + orderQty);
                Console.WriteLine("Total Amount: " + bill);
            }
            else
            {
                Console.WriteLine("Insufficient stock!");
            }
        }
    }
}
