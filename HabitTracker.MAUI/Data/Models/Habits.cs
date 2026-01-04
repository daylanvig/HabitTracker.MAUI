using SQLite;

namespace HabitTracker.MAUI.Data.Models;

class Habits
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }
    public required string Name { get; set; }
}
