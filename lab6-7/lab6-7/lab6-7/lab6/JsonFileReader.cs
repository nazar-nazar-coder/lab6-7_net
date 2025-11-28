using System.IO;
using System.Text.Json;

namespace lab6_7
{
    public class JsonFileReader : IFileLoader
    {
        public async Task<T> LoadAsync<T>(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не знайдено", path);

            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
