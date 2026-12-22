
using Gorkhaliner.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Gorkhaliner.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Enquiry> Enquiries { get; set; }
    }
}
