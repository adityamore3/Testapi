using Microsoft.EntityFrameworkCore;

namespace Testapi.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Model.Employee> Employees { get; set; }
    }
    
    
}
