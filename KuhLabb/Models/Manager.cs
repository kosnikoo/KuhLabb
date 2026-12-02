using KuhLabb.Interfaces;

namespace KuhLabb.Models
{
    public class Manager : IProductManager
    {
        public string Name { get; private set; }

        public Manager(string name)
        {
            Name = name;
        }
    }
}
