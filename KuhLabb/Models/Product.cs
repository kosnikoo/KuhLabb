using KuhLabb.Interfaces;

namespace KuhLabb.Models
{
    public class Product : IStoreItem
    {
        public string Name { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int Count { get; private set; }

        public Product(string name, decimal price, int count)
        {
            EditProduct(name, price, count);
        }

        public void EditProduct(string name, decimal price, int count)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("название не может быть пустым");
            if (count < 0) throw new ArgumentException("количество не может быть отрицательным");
            if (price < 0) throw new ArgumentException("цена не может быть отрицательной");

            this.Name = name;
            this.Price = price;
            this.Count = count;
        }

        internal void DecreaseCount(int count) { Count -= count; }
    }
}
