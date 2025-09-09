using CVBuilder_WebOEL.Models;
using Microsoft.EntityFrameworkCore;

namespace CVBuilder_WebOEL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<ResumeData> Resumes { get; set; }
    }
}