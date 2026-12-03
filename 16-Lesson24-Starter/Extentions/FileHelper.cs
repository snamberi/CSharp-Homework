using Lesson24.Enums;

namespace Lesson24.Extentions
{
    internal static class FileHelper<T>
    {
        private static string GetPath(FILE_TYPES fileType)
        {
            string directory = Path.Combine(AppContext.BaseDirectory, "Data");
            Directory.CreateDirectory(directory);
            return Path.Combine(directory, fileType + ".txt");
        }

        public static void WriteInFile(FILE_TYPES fileType, T entity, bool append = true)
        {
            using (StreamWriter writer = new StreamWriter(GetPath(fileType), append: append))
            {
                writer.WriteLine(entity);
            }
        }

        public static void WriteInFile(FILE_TYPES fileType, List<T> values, bool append = true)
        {
            using (StreamWriter writer = new StreamWriter(GetPath(fileType), append: append))
            {
                foreach (T entity in values)
                {
                    writer.WriteLine(entity);
                }
            }
        }
    }
}
