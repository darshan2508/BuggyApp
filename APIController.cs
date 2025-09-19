using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;

namespace BuggyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class APIController : ControllerBase
    {
        private readonly string connectionString = "YourConnectionString"; // Replace with your actual connection string

        [HttpGet]
        public IActionResult GetData()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                const string query = "SELECT * FROM Invoices";
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        var invoices = new List<Invoice>();
                        while (reader.Read())
                        {
                            var invoice = new Invoice
                            {
                                Id = reader.GetInt32(0),
                                // Populate other properties of the Invoice class
                            };
                            // Populate other properties of the Invoice class
                            invoices.Add(invoice);
                        }

                        return Ok(invoices);
                    }
                }
            }
        }
    }

    public class Invoice
    {
        public int Id { get; set; }
        // Add other properties of the Invoice class
    }
}