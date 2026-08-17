using System;
using System.Text;
using CSharp.Activity.Collections;
using CSharp.Activity.CoreUtilities;

namespace Activity8.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create the customer collection
            CustomerInfoCollection customers = new CustomerInfoCollection();

            // Create CustomerInfo objects
            CustomerInfo customer1 = new CustomerInfo(
                1,
                "John Smith",
                "10 Main Street",
                "john@example.com");

            CustomerInfo customer2 = new CustomerInfo(
                2,
                "Jane Smith",
                "20 High Street",
                "jane@example.com");

            CustomerInfo customer3 = new CustomerInfo(
                3,
                "David Brown",
                "30 Park Road",
                "david@example.com");

            CustomerInfo customer4 = new CustomerInfo(
                4,
                "Sarah Wilson",
                "40 Lake Avenue",
                "sarah@example.com");

            // Add customers
            Console.WriteLine("Adding customers...");

            Console.WriteLine(
                $"Customer 1 added at index: {customers.Add(customer1)}");

            Console.WriteLine(
                $"Customer 2 added at index: {customers.Add(customer2)}");

            Console.WriteLine(
                $"Customer 3 added at index: {customers.Add(customer3)}");

            // Insert customer 4
            customers.Insert(1, customer4);

            Console.WriteLine(
                $"Customer 4 inserted at index: {customers.IndexOf(customer4)}");

            // Test Contains
            Console.WriteLine();
            Console.WriteLine(
                $"Contains Customer 1: {customers.Contains(customer1)}");

            Console.WriteLine(
                $"Contains Customer 4: {customers.Contains(customer4)}");

            // Test IndexOf
            Console.WriteLine();
            Console.WriteLine(
                $"Index of Customer 1: {customers.IndexOf(customer1)}");

            Console.WriteLine(
                $"Index of Customer 4: {customers.IndexOf(customer4)}");

            // Test indexer
            Console.WriteLine();
            Console.WriteLine(
                $"Customer at index 0: {customers[0].Name}");

            // Build output using StringBuilder
            StringBuilder output = new StringBuilder();

            output.AppendLine("CUSTOMER INFORMATION");
            output.AppendLine("====================");
            output.AppendLine();

            for (int i = 0; i < customers.Count; i++)
            {
                CustomerInfo customer = customers[i];

                output.AppendLine($"ID: {customer.ID}");
                output.AppendLine($"Name: {customer.Name}");
                output.AppendLine($"Address: {customer.Address}");
                output.AppendLine($"Email: {customer.Email}");
                output.AppendLine("--------------------");
            }

            // Test Remove
            customers.Remove(customer3);

            Console.WriteLine();
            Console.WriteLine(
                $"Customer 3 removed: {!customers.Contains(customer3)}");

            // Create file handling object
            string filePath = "customers.txt";

            FileHandling fileHandling = new FileHandling(filePath);

            // Write customer information to disk
            fileHandling.WriteToDisk(output.ToString());

            Console.WriteLine();
            Console.WriteLine($"Customer information written to: {filePath}");

            // Read customer information from disk
            string fileContents = fileHandling.ReadFromDisk();

            Console.WriteLine();
            Console.WriteLine("Contents read from file:");
            Console.WriteLine("========================");
            Console.WriteLine(fileContents);

            Console.WriteLine("Press ENTER to exit...");
            Console.ReadLine();
        }
    }
}
