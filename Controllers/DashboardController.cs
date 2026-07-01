using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Retail.Api.Data;
namespace Retail.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
   private readonly RetailDbContext _context;
   public DashboardController(RetailDbContext context)
   {
       _context = context;
   }
   [HttpGet("today")]
   public async Task<IActionResult> GetTodayDashboard()
   {
       var today = DateTime.Today;
       var tomorrow = today.AddDays(1);
       var todaysSales = await _context.Sales
           .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow)
           .ToListAsync();
       var result = new
       {
           totalBills = todaysSales.Count,
           totalSales = todaysSales.Sum(s => s.Amount),
           totalQuantity = todaysSales.Sum(s => s.Quantity)
       };
       return Ok(result);
   }
}