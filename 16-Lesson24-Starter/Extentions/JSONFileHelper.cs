namespace Lesson24.Extentions
{
    internal static class JSONFileHelper<T>
    {
        private static readonly string[] _paths = new string[]
        {
            Path.Combine(AppContext.BaseDirectory, "Data", "Hotels.json"),
            Path.Combine(AppContext.BaseDirectory, "Data", "Rooms.json"),
            Path.Combine(AppContext.BaseDirectory, "Data", "Users.json")
        };

        // Lecture starter: JSON serialization methods are not yet implemented.
    }
}
