using KuhLabb.Interfaces;

namespace KuhLabb.Models
{
    public class Admin : IProductManager, IUserManager
    {
        public string Name { get; private set; }

        public Admin(string name)
        {
            Name = name;
        }
    }
}
