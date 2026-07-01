using Microsoft.AspNetCore.Mvc;
using Retail.Api.Data;
using Microsoft.EntityFrameworkCore;
[ApiController]
[Route("api/sales")]
public class SalesController : ControllerBase
{
   private readonly RetailDbContext _context;
   public SalesController(RetailDbContext context)
   {
       _context = context;
   }
    [HttpGet("today")]
    public async Task<IActionResult> GetTodaySales()
    {
    var today = DateTime.Today;
    var tomorrow = today.AddDays(1);
    var sales = await _context.Sales
        .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow)
        .ToListAsync();
    return Ok(sales);
    }
   [HttpPost]
   public async Task<IActionResult> AddSale(Sale sale)
   {
       _context.Sales.Add(sale);
       await _context.SaveChangesAsync();
       return Ok(sale);
   }
   [HttpGet]
    public async Task<IActionResult> GetAllSales()
    {
        var sales = await _context.Sales.ToListAsync();
        return Ok(sales);
    }
}