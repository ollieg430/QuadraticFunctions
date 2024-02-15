using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Quadratic_Functions.Models
{

    public class AppContext : DbContext {
        public AppContext(DbContextOptions<AppContext> options)
        : base(options)
        { }

        public DbSet<TermandDefinition> TermAndDefinition { get; set; }
    }

public class TermandDefinition
    {
        public string Term { get; set; }
        public string Definition { get; set; }
    }
}
