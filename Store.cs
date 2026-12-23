using System.Text.Encodings.Web;
using System.Text.Json;

namespace ClientServiceARM
{
    public static class Store
    {
        private static readonly string FilePath =
            Path.Combine(AppContext.BaseDirectory, "consultations.json");

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public static List<Consultation> Load()
        {
            if (!File.Exists(FilePath)) return new List<Consultation>();
            try
            {
                return JsonSerializer.Deserialize<List<Consultation>>(File.ReadAllText(FilePath), Options)
                       ?? new List<Consultation>();
            }
            catch
            {
                return new List<Consultation>();
            }
        }

        public static void Save(List<Consultation> items) =>
            File.WriteAllText(FilePath, JsonSerializer.Serialize(items, Options));
    }
}
