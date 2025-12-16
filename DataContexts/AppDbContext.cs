using ApiServico.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiServico.DataContexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        // ..

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }

    }
}
