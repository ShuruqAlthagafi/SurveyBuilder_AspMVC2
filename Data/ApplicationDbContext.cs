using Microsoft.EntityFrameworkCore;
using SurveyBuilder.Models;

namespace SurveyBuilder.Data
{


    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Survey> Surveys { get; set; }
    }



}
