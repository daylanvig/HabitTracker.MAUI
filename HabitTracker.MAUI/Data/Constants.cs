namespace HabitTracker.MAUI.Data;


static class Constants
{
    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, "HabitTracker.db3");
}
