using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly string connectionString = "YourConnectionString"; // Replace with your actual connection string

        [HttpGet]
        public IActionResult GetInvoice()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                const string query = "SELECT * FROM Invoices WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", 1); // Replace with the actual invoice ID you want to fetch

                    using (var reader = command.ExecuteReader())
                    {
                        var invoice = new Invoice();
                        if (reader.Read())
                        {
                            // Populate properties of the Invoice class
                            invoice.Id = reader.GetInt32(0);
                            // Populate other properties of the Invoice class
                        }

                        return Ok(invoice);
                    }
                }
            }
        }
    }


    public class Item
    {
        public string name { get; set; }
        public double price { get; set; }
    }
    
}
