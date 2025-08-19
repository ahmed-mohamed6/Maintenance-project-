using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceServiceMVC.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessionalsApiController : ControllerBase
    {
        // GET: api/v1/professionals
        [HttpGet]
        public ActionResult<IEnumerable<object>> GetProfessionals()
        {
            // In real case: fetch from repository/db
            var professionals = new List<object>
            {
                new { Id = 1, Name = "John Doe", ServiceType = "Plumber", PricePerHour = 20, Rating = 4.5 },
                new { Id = 2, Name = "Jane Smith", ServiceType = "Electrician", PricePerHour = 25, Rating = 4.8 }
            };

            return Ok(professionals);
        }

        // GET: api/v1/professionals/dashboard
        [Authorize(Roles = "Professional")]
        [HttpGet("dashboard")]
        public ActionResult<IEnumerable<object>> GetDashboard()
        {
            // Example data: assigned requests
            var assignedRequests = new List<object>
            {
                new { RequestId = 101, Customer = "Alice", Service = "Plumbing", Status = "Pending" },
                new { RequestId = 102, Customer = "Bob", Service = "Electricity", Status = "Accepted" }
            };

            return Ok(assignedRequests);
        }

        // GET: api/v1/professionals/myservices
        [Authorize(Roles = "Professional")]
        [HttpGet("myservices")]
        public ActionResult<IEnumerable<object>> GetMyServices()
        {
            // Example data: services offered by the logged-in professional
            var services = new List<object>
            {
                new { ServiceId = 1, Name = "Pipe Fixing", PricePerHour = 20 },
                new { ServiceId = 2, Name = "Leak Detection", PricePerHour = 30 }
            };

            return Ok(services);
        }
    }
}
