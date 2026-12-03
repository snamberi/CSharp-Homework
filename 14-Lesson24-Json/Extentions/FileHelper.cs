using Lesson24.Enums;
using System.Text.Json;

namespace Lesson24.Extentions
{
    internal static class FileHelper<T>
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true
        };

        private static string GetPath(FILE_TYPES fileType)
        {
            string directory = Path.Combine(AppContext.BaseDirectory, "Data");
            Directory.CreateDirectory(directory);
            return Path.Combine(directory, fileType + ".json");
        }

        public static List<T> ReadFromFile(FILE_TYPES fileType)
        {
            string path = GetPath(fileType);
            if (!File.Exists(path))
                return new List<T>();

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<T>>(json, Options)
                ?? new List<T>();
        }

        public static void WriteInFile(FILE_TYPES fileType, T entity, bool append = true)
        {
            WriteInFile(fileType, new List<T> { entity }, append);
        }

        public static void WriteInFile(FILE_TYPES fileType, List<T> values, bool append = true)
        {
            List<T> items = append ? ReadFromFile(fileType) : new List<T>();
            items.AddRange(values);
            string path = GetPath(fileType);
            string json = JsonSerializer.Serialize(items, Options);
            // Replace the old file only after the new JSON has been written.
            File.WriteAllText(path + ".tmp", json);
            File.Move(path + ".tmp", path, true);
        }
    }
}
