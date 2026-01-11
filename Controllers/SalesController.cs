using Microsoft.AspNetCore.Mvc;
namespace Retail.Api.Controllers
{
    [ApiController]
    [Route("api/sales")]
    public class SalesController : ControllerBase
    {
        [HttpGet("today")]
        public IActionResult GetTodaySales()
        {

            return Ok(new 
            {
            Date = DateTime.UtcNow.Date, 
            TotalBills = 150,
            TotalSales = 12500.75,
            Profit = 3500.50 });
        }
    }
}