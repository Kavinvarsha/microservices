using Microsoft.EntityFrameworkCore;
using SchoolManagement.AuthService.Models;

namespace SchoolManagement.AuthService.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
