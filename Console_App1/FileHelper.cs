using System.Text.Json;
using Console_App1.Models;

namespace Console_App1.Helpers
{
    public static class FileHelper
    {
        static string path = "data.json";

        public static List<Classroom> Load()
        {
            if (!File.Exists(path))
                return new List<Classroom>();

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Classroom>>(json) ?? new List<Classroom>();
        }

        public static void Save(List<Classroom> classrooms)
        {
            string json = JsonSerializer.Serialize(classrooms, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}
