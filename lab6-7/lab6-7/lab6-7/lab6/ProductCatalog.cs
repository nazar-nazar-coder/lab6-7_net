using System.Collections.ObjectModel;

namespace lab6_7
{
    public class ProductCatalog
    {
        public ObservableCollection<Product> Products { get; private set; }

        public ProductCatalog()
        {
            Products = new ObservableCollection<Product>();
        }

        public void Add(Product product) => Products.Add(product);

        public void Remove(Product product) => Products.Remove(product);

        public List<Product> FilterByQuantity(int threshold)
        {
            return Products
                .Where(p => p.Quantity < threshold)
                .OrderBy(p => p.Quantity)
                .ToList();
        }

        public async Task SaveAsync(string path, IFileSaver saver)
        {
            await saver.SaveAsync(path, Products.ToList());
        }

        public async Task LoadAsync(string path, IFileLoader loader)
        {
            var loaded = await loader.LoadAsync<List<Product>>(path);
            Products.Clear();

            foreach (var product in loaded)
                Products.Add(product);
        }

        // ======================== LINQ METHODS ========================

        // 1. Пошук за частиною назви або сорту
        public List<Product> Search(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<Product>();

            text = text.ToLower();

            return Products
                .Where(p => p.Name.ToLower().Contains(text) ||
                            p.Grade.ToLower().Contains(text))
                .ToList();
        }

        // 2. Отримати всі унікальні сорти продуктів
        public List<string> GetUniqueGrades()
        {
            return Products
                .Select(p => p.Grade)
                .Distinct()
                .ToList();
        }

        // 3. Знайти 3 найдешевші продукти
        public List<Product> GetCheapestThree()
        {
            return Products
                .OrderBy(p => p.Price)
                .Take(3)
                .ToList();
        }

        // 4. Розрахунок середньої вартості
        public decimal GetAveragePrice()
        {
            if (!Products.Any())
                return 0;

            return Products
                .Average(p => p.Price);
        }

        // 5. Групування товарів за сортом (Grade)
        public IEnumerable<IGrouping<string, Product>> GroupByGrade()
        {
            return Products
                .GroupBy(p => p.Grade)
                .OrderByDescending(g => g.Key); // відсортовано за спаданням
        }
    }
}
