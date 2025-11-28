namespace lab6_7
{
    public interface IFileLoader
    {
        Task<T> LoadAsync<T>(string path);
    }
}
