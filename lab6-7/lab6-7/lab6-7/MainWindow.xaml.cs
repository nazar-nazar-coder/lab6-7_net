using lab6_7;
using Microsoft.Win32;
using System.Windows;

namespace lab6_7
{
    public partial class MainWindow : Window
    {
        private ProductCatalog catalog = new();
        private JsonFileWriter writer = new();
        private JsonFileReader reader = new();

        public MainWindow()
        {
            InitializeComponent();
            ProductList.ItemsSource = catalog.Products;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var p = new Product(
                    NameBox.Text,
                    decimal.Parse(PriceBox.Text),
                    GradeBox.Text,
                    int.Parse(QuantityBox.Text)
                );

                catalog.Add(p);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ProductList.SelectedItem is Product selected)
            {
                catalog.Remove(selected);
            }
            else
            {
                MessageBox.Show("Оберіть елемент для видалення.");
            }
        }


        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog { Filter = "JSON file|*.json" };
            if (dlg.ShowDialog() == true)
                await catalog.SaveAsync(dlg.FileName, writer);
        }

        private async void Load_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "JSON file|*.json" };
            if (dlg.ShowDialog() == true)
                await catalog.LoadAsync(dlg.FileName, reader);
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            int threshold = int.Parse(FilterBox.Text);
            var filtered = catalog.FilterByQuantity(threshold);

            FilterList.ItemsSource = filtered;
        }

        // ================= LINQ: Пошук ==================
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var text = SearchBox.Text.Trim();

            var result = catalog.Search(text);

            FilterList.ItemsSource = result;
        }

        // ================= Унікальні сорти ==================
        private void UniqueGrades_Click(object sender, RoutedEventArgs e)
        {
            var grades = catalog.GetUniqueGrades();

            FilterList.ItemsSource = grades;
        }

        // ================= 3 найдешевших ==================
        private void CheapestThree_Click(object sender, RoutedEventArgs e)
        {
            var result = catalog.GetCheapestThree();

            FilterList.ItemsSource = result;
        }

        // ================= Середня вартість ==================
        private void AveragePrice_Click(object sender, RoutedEventArgs e)
        {
            var avg = catalog.GetAveragePrice();

            MessageBox.Show($"Середня вартість продукції: {avg} грн");
        }

        // ================= Групування ==================
        private void GroupByGrade_Click(object sender, RoutedEventArgs e)
        {
            var groups = catalog.GroupByGrade();

            // Перетворюємо групи на плоский список для відображення
            var list = new List<string>();

            foreach (var group in groups)
            {
                list.Add($"Сорт: {group.Key}");
                list.AddRange(group.Select(p => $"   {p.Name} — {p.Price} грн, {p.Quantity} шт."));
            }

            FilterList.ItemsSource = list;
        }

    }
}