using HabitTracker.MAUI.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.MAUI.Data;

partial class Database : DbContext
{
    public required DbSet<Habits> Habits { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        // Future: Move to dependency injetion
        optionsBuilder.UseSqlite(Constants.DatabasePath);
    }
}
