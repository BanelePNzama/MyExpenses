using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MyExpenses.Models
{
    public class ExpensesDbContext: DbContext
    {
        public DbSet<Expenses> Expenses { get; set; }

        public ExpensesDbContext(DbContextOptions<ExpensesDbContext> options)
            :base(options)
        {
        
        }
    }
}
