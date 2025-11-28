namespace lab6_7
{
    public interface IFileSaver
    {
        Task SaveAsync<T>(string path, T data);
    }
}
