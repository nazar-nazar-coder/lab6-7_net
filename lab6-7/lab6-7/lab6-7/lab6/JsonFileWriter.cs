using System.Text.Json;
using System.IO;


namespace lab6_7
{
    public class JsonFileWriter : IFileSaver
    {
        public async Task SaveAsync<T>(string path, T data)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(path, json);
        }
    }
}
