using System.Text.Json;

namespace Store_Management_System.Services
{
    public static class JsonStorage
    {
        private static readonly string FolderPath = Path.Combine(AppContext.BaseDirectory, "Data");

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true
        };

        public static void Save<T>(string fileName, List<T> data)
        {
            Directory.CreateDirectory(FolderPath);

            string path = Path.Combine(FolderPath, fileName);

            string json = JsonSerializer.Serialize(data, Options);

            File.WriteAllText(path, json);
        }

        public static List<T> Load<T>(string fileName)
        {
            string path = Path.Combine(FolderPath, fileName);

            if (!File.Exists(path))
            {
                return new List<T>();
            }

            string json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
        }
    }
}