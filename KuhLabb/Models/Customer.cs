namespace KuhLabb.Models
{
    public class Customer
    {
        public string Name { get; private set; }
        public decimal Balance { get; private set; }
        public List<Product> Cart { get; private set; } = new List<Product>();

        public Customer(string name, decimal balance)
        {
            if (balance < 0) throw new ArgumentException("баланс не может быть отрицательным");
            Name = name;
            Balance = balance;
        }

        public void AddToCart(Product product)
        {
            if (Cart.Count >= 5) throw new InvalidOperationException("в корзине не может быть больше 5 товаров");
            int productsInCart = 0;
            foreach (Product cartProduct in Cart)
            {
                if (cartProduct == product) productsInCart++;
            }
            if (productsInCart >= product.Count) throw new InvalidOperationException("товара нет на складе");
            Cart.Add(product);
        }

        public decimal GetCartTotal()
        {
            decimal total = 0;
            foreach (Product product in Cart) total += product.Price;
            return total;
        }

        public void Purchase()
        {
            if (Cart.Count == 0) throw new InvalidOperationException("корзина пуста");
            if (Balance < GetCartTotal()) throw new InvalidOperationException("недостаточно денег на балансе");

            List<Product> checkedProducts = new List<Product>();
            foreach (Product product in Cart)
            {
                if (checkedProducts.Contains(product)) continue;
                checkedProducts.Add(product);

                int quantity = 0;
                foreach (Product cartProduct in Cart)
                {
                    if (cartProduct == product) quantity++;
                }
                if (product.Count < quantity) throw new InvalidOperationException("недостаточно товара на складе");
            }

            decimal total = GetCartTotal();
            foreach (Product product in Cart)
            {
                product.DecreaseCount(1);
            }
            Balance -= total;
            Cart.Clear();
        }

        public void TopUp(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("сумма должна быть больше нуля");
            Balance += amount;
        }
    }
}
