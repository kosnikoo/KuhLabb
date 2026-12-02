using System.Windows;
using KuhLabb.Views;

namespace KuhLabb
{
    public class Program
    {
        [STAThread]
        public static void Main()
        {
            var app = new Application();
            app.Run(new LoginWindow());
        }
    }
}
