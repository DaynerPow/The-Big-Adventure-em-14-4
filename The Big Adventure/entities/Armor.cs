using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Big_Adventure.entities.baseEntity;

namespace The_Big_Adventure.entities
{
    public class Armor : Item
    {
        public Armor(string Name, int Price, int Defence) : base(Name, Price, Defence)
        {

        }

        public int getDefence()
        {
            return getValue();
        }
    }
}
