using AuthSampleToken.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace AuthSampleToken.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opt) : base(opt) { }
        public DbSet<User> Users { get; set; }
    }

}
