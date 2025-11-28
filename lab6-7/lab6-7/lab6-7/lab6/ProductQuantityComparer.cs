namespace lab6_7
{
    public class ProductQuantityComparer : IComparer<Product>
    {
        public int Compare(Product? x, Product? y)
        {
            if (x == null || y == null) return 0;
            return x.Quantity.CompareTo(y.Quantity);
        }
    }
}
