using Azure;
using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Azure_Tables
{
    class Program
    {
       
            // Define an entity class
            public class CustomerEntity : ITableEntity
            {
                public string PartitionKey { get; set; }
                public string RowKey { get; set; }
                public string Email { get; set; }
                public string PhoneNumber { get; set; }
                public ETag ETag { get; set; }
                public DateTimeOffset? Timestamp { get; set; }
            }

            static void Main(string[] args)
            {
                string connectionString = "ConnectionString";
                string tableName = "Customers";

                // Create a TableServiceClient
                TableServiceClient serviceClient = new TableServiceClient(connectionString);

                // Create the table if it doesn't exist
                TableClient tableClient = serviceClient.GetTableClient(tableName);
                tableClient.CreateIfNotExists();
                Console.WriteLine($"Table '{tableName}' is ready.");

                // Create a new entity
                var customer = new CustomerEntity
                {
                    PartitionKey = "Smith",
                    RowKey = "001",
                    Email = "smith@example.com",
                    PhoneNumber = "123-456-7890"
                };

                // Insert or update the entity
                tableClient.UpsertEntity(customer);
                Console.WriteLine("Inserted/Updated entity.");

                // Query the table
                Console.WriteLine("Querying entities:");
                Pageable<CustomerEntity> queryResults = tableClient.Query<CustomerEntity>(c => c.PartitionKey == "Smith");
                foreach (CustomerEntity c in queryResults)
                {
                    Console.WriteLine($"Name: {c.PartitionKey}, ID: {c.RowKey}, Email: {c.Email}, Phone: {c.PhoneNumber}");
                }
            }
        }
    }