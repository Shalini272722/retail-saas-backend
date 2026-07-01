using Microsoft.EntityFrameworkCore;
namespace Retail.Api.Data
{
   public class RetailDbContext : DbContext
   {
       public RetailDbContext(DbContextOptions<RetailDbContext> options)
           : base(options)
       {
       }
       public DbSet<Sale> Sales { get; set; }
   }
   public class Sale
   {
       public int Id { get; set; }
       public DateTime SaleDate { get; set; }
       public string ProductName { get; set; }
       public int Quantity { get; set; }
       public decimal Amount { get; set; }
   }
}