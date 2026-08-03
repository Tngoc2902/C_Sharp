using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp2
{
    internal class Controller
    {
        private List<Products> _list = new();
        private List<Customer> _customer = new();
        string NameCus, emailCus, phoneCus, addressCus;
        string nameProducts, desciptionProducts;
        int quantityProducts;
        decimal priceProducts;
        DateTime createAt = DateTime.Now;

        public void AddProduct(Products product)
        {
            while (true)
            {
                Console.Write("Enter the Name: ");
                nameProducts = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(nameProducts))
                    break;
                Console.WriteLine("Error: Name cannot be empty. Please enter again.");
            }
            while (true)
            {
                Console.Write("Enter the Description: ");
                desciptionProducts = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(desciptionProducts))
                    break;
                Console.WriteLine("Error: Description cannot be empty. Please enter again.");
            }
            while (true)
            {
                Console.Write("Enter the Price: ");
                if (decimal.TryParse(Console.ReadLine(), out priceProducts) && priceProducts > 0)
                    break;
                Console.WriteLine("Error: Price must be a positive number. Please enter again.");
            }
            while (true)
            {
                Console.Write("Enter the Quantity: ");
                if (int.TryParse(Console.ReadLine(), out quantityProducts) && quantityProducts >= 0)
                    break;
                Console.WriteLine("Error: Quantity must be a non-negative integer. Please enter again.");
            }
            product = new Products(nameProducts, desciptionProducts, priceProducts, quantityProducts, createAt);
            _list.Add(product);
        }
        public void GetAllProducts()
        {
            if (_list.Count == 0)
            {
                Console.WriteLine("No products available.");
                return;
            }
            else
            {
                foreach (var product in _list)
                {
                    Console.WriteLine(product);
                }
            }
        }

        public void editProducts(Products products)
        {
            Console.Write("Enter the Name of the product to edit: ");
            var name = Console.ReadLine();
            var product = _list.FirstOrDefault(products => products.NameProduct.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }
            Console.WriteLine("Editing product: " + product.NameProduct);
            while (true)
            {
                Console.Write("Enter the Name: ");
                nameProducts = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(nameProducts))
                    break;
                Console.WriteLine("Error: Name cannot be empty. Please enter again.");
            }
            while (true)
            {
                Console.Write("Enter the Description: ");
                desciptionProducts = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(desciptionProducts))
                    break;
                Console.WriteLine("Error: Description cannot be empty. Please enter again.");
            }
            while (true)
            {
                Console.Write("Enter the Price: ");
                if (decimal.TryParse(Console.ReadLine(), out priceProducts) && priceProducts > 0)
                    break;
                Console.WriteLine("Error: Price must be a positive number. Please enter again.");
            }
            while (true)
            {
                Console.Write("Enter the Quantity: ");
                if (int.TryParse(Console.ReadLine(), out quantityProducts) && quantityProducts >= 0)
                    break;
                Console.WriteLine("Error: Quantity must be a non-negative integer. Please enter again.");
            }
            product.NameProduct = nameProducts;
            product.DescriptionProduct = desciptionProducts;
            product.PriceProduct = priceProducts;
            product.QuantityProduct = quantityProducts;
            product.CreatedAt = DateTime.Now;
            Console.WriteLine("Product updated successfully.");

        }

        public void DeleteProduct(Products products)
        {
            Console.Write("Enter the Name of the product to delete: ");
            var name = Console.ReadLine();
            var pro = _list.FirstOrDefault(products => products.NameProduct.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (pro == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }
            else
            {
                _list.Remove(pro);
                Console.WriteLine("Product deleted successfully.");
            }
        }

        public void SavetoJson()
        {
            string json = System.Text.Json.JsonSerializer.Serialize(_list);
            string filePath = "products.json";
            try
            {
                System.IO.File.WriteAllText(filePath, json);
                Console.WriteLine($"Products saved to {filePath}");
                Console.WriteLine(filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to file: {ex.Message}");
            }
        }

        public void LoadFromJson()
        {
            string filePath = "products.json";
            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    string json = System.IO.File.ReadAllText(filePath);
                    _list = System.Text.Json.JsonSerializer.Deserialize<List<Products>>(json) ?? new List<Products>();
                    Console.WriteLine($"Products loaded from {filePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading from file: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine($"File {filePath} does not exist.");
            }
        }

        public void SavetoJson(string filePath = "products.json")
        {
            string json = System.Text.Json.JsonSerializer.Serialize(_list);
            try
            {
                System.IO.File.WriteAllText(filePath, json);
                Console.WriteLine($"Products saved to {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving to file: {ex.Message}");
            }
        }

        public List<Products> SearchName()
        {
            Console.Write("Enter the Name of the product to search: ");
            nameProducts = Console.ReadLine() ?? string.Empty;
            var found = _list
                .Where(p => p.NameProduct.Contains(nameProducts, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (found.Count == 0) Console.WriteLine("Not found.");
            else
                foreach (var p in found)
                    Console.WriteLine(p.ToString());
            return found;
        }

        public void CheckOutModel(Products pro, Customer customers)
        {
            Console.Write("Enter the Name of the product to checkout: ");
            var name = Console.ReadLine();

            var product = _list.FirstOrDefault(products => products.NameProduct.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }
            else
            {
                while (true)
                {
                    Console.WriteLine("Enter information customer for checkout");
                    while (true)
                    {
                        Console.Write("Enter the Name: ");
                        NameCus = Console.ReadLine() ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(NameCus))
                            break;
                        Console.WriteLine("Error: Name cannot be empty. Please enter again.");
                    }
                    while (true)
                    {
                        Console.Write("Enter the Email: ");
                        emailCus = Console.ReadLine() ?? string.Empty;
                        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                        if (!string.IsNullOrWhiteSpace(emailCus) && Regex.IsMatch(emailCus, emailPattern))
                            break;
                        Console.WriteLine("Error: Invalid email format. Please enter again.");
                    }

                    while (true)
                    {
                        Console.Write("Enter the Phone Numbers: ");
                        phoneCus = Console.ReadLine() ?? string.Empty;
                        if (!string.IsNullOrWhiteSpace(phoneCus) && Regex.IsMatch(phoneCus, @"^0\d{9}$"))
                            break;
                        Console.WriteLine("Error: Invalid phone number format. Please enter again.");
                    }

                    while (true)
                    {
                        Console.Write("Enter your Address: ");
                        addressCus = Console.ReadLine() ?? string.Empty;
                        if (!string.IsNullOrEmpty(addressCus))
                        {
                            break;
                        }
                        Console.WriteLine("Error: Address cannot be empty. Please enter again.");
                    }
                    customers = new Customer(NameCus, emailCus, phoneCus, addressCus);
                    _customer.Add(customers);

                    if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0 && quantity <= product.QuantityProduct)
                    {
                        product.QuantityProduct -= quantity;
                        Console.WriteLine($"\nInformation customer: {customers}"
                            + $"\nProduct Name: {nameProducts}"
                            + $"\nTotal price: {quantity * product.PriceProduct:C}");
                        Console.WriteLine($"Customer {customers.Name} has successfully checked out {quantity} of {product.NameProduct}.");

                        Console.WriteLine($"Checked out {quantity} of {product.NameProduct}. Remaining stock: {product.QuantityProduct}");
                        if (product.QuantityProduct == 0)
                        {
                            _list.Remove(product);
                            Console.WriteLine($"{product.NameProduct} is now out of stock and has been removed from the list.");
                        }
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid quantity. Please enter a valid number.");
                    }
                }
            }
        }
    }
}
