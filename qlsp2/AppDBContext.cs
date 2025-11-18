using Microsoft.EntityFrameworkCore;
using qlsp2.Models.Entities;

namespace qlsp2
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }
        public DbSet<Products> products { get; set; }
    }
}
