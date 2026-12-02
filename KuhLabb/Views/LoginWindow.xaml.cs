using System.Windows;
using KuhLabb.Data;

namespace KuhLabb.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StoreDatabase database = new StoreDatabase();
                StoreUser? user = database.Authenticate(LoginTextBox.Text, PasswordTextBox.Password);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.");
                    return;
                }

                ShopWindow shopWindow = new ShopWindow(database, user);
                shopWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка подключения");
            }
        }
    }
}
