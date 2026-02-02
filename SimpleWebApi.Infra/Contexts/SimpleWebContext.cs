using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Infra.Models;

namespace SimpleWebApi.Infra.Contexts
{
    public class SimpleWebContext : DbContext
    {
        public SimpleWebContext(DbContextOptions<SimpleWebContext> options)
            : base(options)
        {
                
        }

        public DbSet<User> Users { get; set; }
    }
}
