using System;
using System.Collections.Generic;

namespace InventoryManagementSystem
{
    class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int ProductId { get; set; }

        public Product(int id, string name, decimal price, int stock)
        {
            ProductId = id;
            Name = name;
            Price = price;
            StockQuantity = stock;
        }
        public void DisplayProduct()
        {
            Console.WriteLine($"ID: {ProductId} | Name: {Name} | Price: ${Price:F2} | Stock: {StockQuantity}");
        }
    }
    class InventoryManager
    {
        private List<Product> inventory = new List<Product>();
        private int nextProductId = 1;
        public void AddProduct()
        {
            Console.WriteLine("\n--- Add New Product ---");
            Console.Write("Enter product name: ");
            string name = Console.ReadLine();
            decimal price;
            while (true)
            {
                Console.Write("Enter product price: $");
                if (decimal.TryParse(Console.ReadLine(), out price) && price >= 0)
                {
                    break;
                }
                Console.WriteLine("Invalid price. Please enter a valid positive number.");
            }
            int stock;
            while (true)
            {
                Console.Write("Enter stock quantity: ");
                if (int.TryParse(Console.ReadLine(), out stock) && stock >= 0)
                {
                    break;
                }
                Console.WriteLine("Invalid quantity. Please enter a valid positive number.");
            }

            Product newProduct = new Product(nextProductId++, name, price, stock);
            inventory.Add(newProduct);
            Console.WriteLine($"\nProduct '{name}' added successfully with ID: {newProduct.ProductId}");
        }

        public void UpdateStock()
        {
            Console.WriteLine("\n--- Update Stock ---");
            if (inventory.Count == 0)
            {
                Console.WriteLine("No products in inventory.");
                return;
            }

            ViewAllProducts();

            Console.Write("\nEnter Product ID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }
            Product productToUpdate = null;
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i].ProductId == productId)
                {
                    productToUpdate = inventory[i];
                    break;
                }
            }
            if (productToUpdate == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            Console.WriteLine($"\nCurrent stock for '{productToUpdate.Name}': {productToUpdate.StockQuantity}");
            Console.WriteLine("1. Add stock (Restock)");
            Console.WriteLine("2. Remove stock (Sale)");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Enter quantity to add: ");
                    if (int.TryParse(Console.ReadLine(), out int addQuantity) && addQuantity > 0)
                    {
                        productToUpdate.StockQuantity += addQuantity;
                        Console.WriteLine($"Stock updated. New stock: {productToUpdate.StockQuantity}");
                    }
                    else
                    {
                        Console.WriteLine("Invalid quantity.");
                    }
                    break;

                case "2":
                    Console.Write("Enter quantity to remove: ");
                    if (int.TryParse(Console.ReadLine(), out int removeQuantity) && removeQuantity > 0)
                    {
                        if (removeQuantity <= productToUpdate.StockQuantity)
                        {
                            productToUpdate.StockQuantity -= removeQuantity;
                            Console.WriteLine($"Stock updated. New stock: {productToUpdate.StockQuantity}");
                        }
                        else
                        {
                            Console.WriteLine("Error: Cannot remove more stock than available.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid quantity.");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid option selected.");
                    break;
            }
        }
        public void ViewAllProducts()
        {
            Console.WriteLine("\n--- Current Inventory ---");

            if (inventory.Count == 0)
            {
                Console.WriteLine("No products in inventory.");
                return;
            }
            foreach (Product product in inventory)
            {
                product.DisplayProduct();
            }

            Console.WriteLine($"\nTotal products: {inventory.Count}");
        }
        public void RemoveProduct()
        {
            Console.WriteLine("\n--- Remove Product ---");

            if (inventory.Count == 0)
            {
                Console.WriteLine("No products in inventory.");
                return;
            }

            ViewAllProducts();

            Console.Write("\nEnter Product ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("Invalid ID format.");
                return;
            }
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i].ProductId == productId)
                {
                    string productName = inventory[i].Name;
                    inventory.RemoveAt(i);
                    Console.WriteLine($"Product '{productName}' removed successfully.");
                    return;
                }
            }

            Console.WriteLine("Product not found.");
        }
        public int DisplayMenu()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("   INVENTORY MANAGEMENT SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Add New Product");
            Console.WriteLine("2. Update Stock");
            Console.WriteLine("3. View All Products");
            Console.WriteLine("4. Remove Product");
            Console.WriteLine("5. Exit");
            Console.WriteLine("========================================");
            Console.Write("Enter your choice (1-5): ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                return choice;
            }
            return 0;
        }
        public void Run()
        {
            bool running = true;

            Console.WriteLine("\nWelcome to the Inventory Management System!");
            while (running)
            {
                int choice = DisplayMenu();
                switch (choice)
                {
                    case 1:
                        AddProduct();
                        break;
                    case 2:
                        UpdateStock();
                        break;
                    case 3:
                        ViewAllProducts();
                        break;
                    case 4:
                        RemoveProduct();
                        break;
                    case 5:
                        Console.WriteLine("\nThank you for using the Inventory Management System!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice. Please enter a number between 1 and 5.");
                        break;
                }
                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            InventoryManager manager = new InventoryManager();
            manager.Run();
        }
    }
}