using Microsoft.EntityFrameworkCore;
using SnoopyJournal.Models.Entities;

namespace SnoopyJournal.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<JournalEntry> JournalEntries { get; set; }
    }
}