using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Lesson25;

internal static class JsonStorage
{
    private static readonly string directory = Path.Combine(AppContext.BaseDirectory, "Data");
    private static readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    public static bool Exists(string fileName)
    {
        return File.Exists(Path.Combine(directory, fileName));
    }

    public static List<T> Load<T>(string fileName)
    {
        string path = Path.Combine(directory, fileName);
        if (!File.Exists(path))
            return new List<T>();

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<T>>(json, options)
            ?? throw new JsonException("Invalid saved list.");
    }

    public static void Save<T>(string fileName, List<T> items)
    {
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, fileName);
        string json = JsonSerializer.Serialize(items, options);

        File.WriteAllText(path + ".tmp", json);
        File.Move(path + ".tmp", path, true);
    }
}
