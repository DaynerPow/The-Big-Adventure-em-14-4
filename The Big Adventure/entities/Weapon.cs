using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Big_Adventure.entities.baseEntity;

namespace The_Big_Adventure.entities
{
    public class Weapon : Item
    {
        public Weapon(string Name, int Price, int Attack) : base(Name, Price, Attack)
        {

        }

        public int getAttack()
        {
            return getValue();
        }
    }
}
