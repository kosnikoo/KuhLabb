using System.Globalization;
using System.Windows;
using KuhLabb.Data;
using KuhLabb.Interfaces;
using KuhLabb.Models;

namespace KuhLabb.Views
{
    public partial class ShopWindow : Window
    {
        private readonly StoreDatabase database;
        private readonly StoreUser user;
        private readonly Customer customer;
        private readonly Shop shop;
        private IProductManager? productManager;
        private IUserManager? userManager;

        public ShopWindow(StoreDatabase database, StoreUser user)
        {
            InitializeComponent();
            this.database = database;
            this.user = user;

            if (user.RoleId == 1)
            {
                Admin admin = new Admin(user.Name);
                productManager = admin;
                userManager = admin;
            }
            else if (user.RoleId == 3)
            {
                productManager = new Manager(user.Name);
            }

            shop = database.LoadShop();
            customer = database.LoadCustomer(user.Id, user.Name, shop);
            WelcomeText.Text = "Здравствуйте, " + user.Name;

            bool isManager = productManager != null;
            AddProductButton.Visibility = isManager ? Visibility.Visible : Visibility.Collapsed;
            EditProductButton.Visibility = isManager ? Visibility.Visible : Visibility.Collapsed;
            RemoveProductButton.Visibility = isManager ? Visibility.Visible : Visibility.Collapsed;

            bool isAdmin = userManager != null;
            UserSectionTitle.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            UserNameTextBox.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            UserLoginTextBox.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            UserNewLoginTextBox.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            UserPasswordBox.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            UserRoleTextBox.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            AddUserButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            EditUserButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            RemoveUserButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;

            RefreshLists();
        }

        private void RefreshLists()
        {
            CatalogList.Items.Clear();
            foreach (Product product in shop.Products)
            {
                CatalogList.Items.Add(product.Name + " — " + product.Price + " ₽ (остаток: " + product.Count + ")");
            }

            CartList.Items.Clear();
            foreach (Product product in customer.Cart)
            {
                CartList.Items.Add(product.Name + " — " + product.Price + " ₽");
            }

            BalanceText.Text = "Баланс: " + customer.Balance + " ₽";
            CartTotalText.Text = "Сумма корзины: " + customer.GetCartTotal() + " ₽";
        }

        private Product GetSelectedProduct()
        {
            if (CatalogList.SelectedIndex < 0) throw new InvalidOperationException("Выберите товар в каталоге.");
            return shop.Products[CatalogList.SelectedIndex];
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() => { customer.AddToCart(GetSelectedProduct()); database.SaveCart(user.Id, customer); });
        }

        private void PurchaseButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() => { customer.Purchase(); database.SavePurchase(user.Id, customer, shop); });
        }

        private void TopUpButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                decimal amount = decimal.Parse(TopUpAmountTextBox.Text, CultureInfo.CurrentCulture);
                customer.TopUp(amount);
                database.SaveBalance(user.Id, customer.Balance);
            });
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                Product product = new Product(ProductNameTextBox.Text, decimal.Parse(ProductPriceTextBox.Text), int.Parse(ProductCountTextBox.Text));
                shop.AddProduct(productManager!, product);
                database.SaveShop(shop);
            });
        }

        private void EditProductButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() =>
            {
                Product product = GetSelectedProduct();
                product.EditProduct(ProductNameTextBox.Text, decimal.Parse(ProductPriceTextBox.Text), int.Parse(ProductCountTextBox.Text));
                database.SaveShop(shop);
            });
        }

        private void RemoveProductButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() => { shop.RemoveProduct(productManager!, GetSelectedProduct()); database.SaveShop(shop); });
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() => database.AddUser(UserNameTextBox.Text, UserLoginTextBox.Text, UserPasswordBox.Password, int.Parse(UserRoleTextBox.Text)));
        }

        private void EditUserButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() => database.EditUser(UserLoginTextBox.Text, UserNameTextBox.Text, UserNewLoginTextBox.Text, UserPasswordBox.Password, int.Parse(UserRoleTextBox.Text)));
        }

        private void RemoveUserButton_Click(object sender, RoutedEventArgs e)
        {
            RunAction(() => database.RemoveUser(UserLoginTextBox.Text));
        }

        private void RunAction(Action action)
        {
            try
            {
                action();
                RefreshLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}
