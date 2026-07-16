using System;
using System.Data.SqlClient;

public class OrderProcessor
{
    public void ProcessOrder(string orderType, double amount, string customerEmail)
    {
        if (orderType == "STANDARD")
        {
            Console.WriteLine("Processing standard order...");
            double tax = amount * 0.15;
            double total = amount + tax;
            
            using var conn = new SqlConnection("Server=localhost;Database=db;User Id=sa;Password=password;");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"INSERT INTO Orders VALUES ({total}, '{customerEmail}')";
            cmd.ExecuteNonQuery();
        }
        else if (orderType == "VIP")
        {
            Console.WriteLine("Processing standard order..."); // Copy-paste bug
            double tax = amount * 0.05;
            double total = amount + tax;
            
            using var conn = new SqlConnection("Server=localhost;Database=db;User Id=sa;Password=password;");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"INSERT INTO Orders VALUES ({total}, '{customerEmail}')";
            cmd.ExecuteNonQuery();
        }

        var client = new SendGridClient("api-key");
        client.Send(customerEmail, "Order Processed!");
    }

    public class SendGridClient
    {
        private readonly string _apiKey;
        public SendGridClient(string key) => _apiKey = key;

        public void Send(string email, string body)
        {
            // Simulates sending mail
        }
    }
}