using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Quadratic_Functions.Models
{

    public class DatabaseContext : DbContext {
        //public termContext(DbContextOptions<termContext> options)
        //    : base(options){ }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase(databaseName: "TermsDB");
        }

        public DbSet<TermandDefinition> TermAndDefinition { get; set; }

        public static void BuildIt()
        {
            using (var context =  new DatabaseContext())
            {
                context.TermAndDefinition.Add(new TermandDefinition { id = 1, Term = "Quadratic Function", Definition = "The expression needed to define a parabola" });
                context.TermAndDefinition.Add(new TermandDefinition { id = 2,Term = "Axis of symmetry", Definition = "A vertical line that passes through the vertex of the parabola" });
                context.TermAndDefinition.Add(new TermandDefinition { id = 3, Term = "Standard form", Definition = "y=ax^2+bx+c" });
                context.TermAndDefinition.Add(new TermandDefinition { id = 4, Term = "Parabola", Definition = "The “u” or “hill” from a quadratic function" });
                context.TermAndDefinition.Add(new TermandDefinition { id = 5, Term = "Maximum", Definition = "Highest point in parabola" });
                context.TermAndDefinition.Add(new TermandDefinition { id = 6, Term = "Minimum", Definition = "Lowest point in parabola" });
                context.TermAndDefinition.Add(new TermandDefinition { id = 7, Term = "Vertex", Definition = "Lowest (or highest) point on the parabola" });
                context.TermAndDefinition.Add(new TermandDefinition { id = 8, Term = "Y-intercept", Definition = "Where the parabola intercepts the y- axis" });

                context.SaveChanges();
            }
        }
    }

    public class TermandDefinition
    {
        public int id { get; set; }
        public string Term { get; set; }
        public string Definition { get; set; }
    }
}
