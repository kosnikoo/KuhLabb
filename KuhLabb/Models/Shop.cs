using KuhLabb.Interfaces;

namespace KuhLabb.Models
{
    public class Shop
    {
        public List<Product> Products { get; private set; } = new List<Product>();
        public List<Customer> Customers { get; private set; } = new List<Customer>();

        public void AddProduct(IProductManager employee, Product product)
        {
            foreach (Product existingProduct in Products)
            {
                if (existingProduct.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Товар с таким названием уже существует.");
                }
            }
            Products.Add(product);
        }

        public void EditProduct(IProductManager employee, string name, string newName, decimal price, int count)
        {
            Product product = FindProduct(name);
            foreach (Product existingProduct in Products)
            {
                if (existingProduct != product && existingProduct.Name.Equals(newName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Товар с таким названием уже существует.");
                }
            }
            product.EditProduct(newName, price, count);
        }

        public void RemoveProduct(IProductManager employee, Product product)
        {
            Products.Remove(product);
        }

        public void AddCustomer(IUserManager employee, Customer customer)
        {
            Customers.Add(customer);
        }

        public Product FindProduct(string name)
        {
            foreach (Product product in Products)
            {
                if (product.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return product;
            }
            throw new InvalidOperationException("товар не найден");
        }
    }
}
