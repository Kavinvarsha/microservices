using Microsoft.EntityFrameworkCore;
using SchoolManagement.RecordService.Models;

namespace SchoolManagement.RecordService.Data
{
    public class RecordDbContext : DbContext
    {
        public RecordDbContext(DbContextOptions<RecordDbContext> options) : base(options)
        {
        }

        public DbSet<Record> Records { get; set; }
    }
}
