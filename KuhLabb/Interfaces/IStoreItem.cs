using System;
using System.Collections.Generic;
using System.Text;

namespace KuhLabb.Interfaces
{
    public interface IStoreItem
    {
        string Name { get; }
        decimal Price { get; }
    }
}
