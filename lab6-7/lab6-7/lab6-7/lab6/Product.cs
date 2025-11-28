namespace lab6_7
{
    public class Product : IComparable<Product>
    {
        public string Name { get; set; }          // Вид продукції
        public decimal Price { get; set; }        // Вартість
        public string Grade { get; set; }         // Сорт
        public int Quantity { get; set; }         // Кількість

        public Product() { }

        public Product(string name, decimal price, string grade, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва не може бути порожньою.");

            if (price <= 0)
                throw new ArgumentException("Ціна має бути більшою за 0.");

            if (quantity < 0)
                throw new ArgumentException("Кількість не може бути від’ємною.");

            Name = name;
            Price = price;
            Grade = grade;
            Quantity = quantity;
        }

        public int CompareTo(Product? other)
        {
            if (other == null) return 1;
            return Quantity.CompareTo(other.Quantity);
        }

        public override string ToString()
        {
            return $"{Name} | {Price} грн | Сорт: {Grade} | Кількість: {Quantity}";
        }
    }
}
