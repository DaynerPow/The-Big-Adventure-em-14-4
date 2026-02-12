using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Big_Adventure.entities;

namespace The_Big_Adventure.game
{
    internal class WeaponGenerator
    {
        private Random rand = new Random();

        private readonly string[] weaponNames =
        {
            "Булава",
            "Платиновий меч",
            "Сокира лісника",
            "Мачете",
            "Магічні Шурикени",
            "Проклятий посох"
        };

            public Weapon GenerateWeapon()
            {
                int index = rand.Next(0, weaponNames.Length);
                string name = weaponNames[index];

                int attack = rand.Next(5, 51);
                int price = attack * 10;

                return new Weapon(name, price, attack);
            }

            public List<Weapon> generateWeapons(int count)
            {
                List<Weapon> weapons = new List<Weapon>();

                for (int i = 0; i < count; i++)
                {
                    weapons.Add(GenerateWeapon());
                }

                return weapons;
            }
        
    }
}
