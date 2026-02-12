using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Big_Adventure.entities;

namespace The_Big_Adventure.game
{
    internal class ArmorGenerator
    {
        private Random rand = new Random();

        private readonly string[] armorNames =
        {
            "Залізна броня",
            "Кольчуга",
            "Магічна накидка",
            "Плащ спритності",
            "Рукавички сили",
            "Шипаста броня"
        };

        public Armor GenerateArmor()
        {
            int index = rand.Next(0, armorNames.Length);
            string name = armorNames[index];

            int defence = rand.Next(5, 51);
            int price = defence * 10;

            return new Armor(name, price, defence);
        }

        public List<Armor> generateArmors(int count)
        {
            List<Armor> armors = new List<Armor>();

            for (int i = 0; i < count; i++)
            {
                armors.Add(GenerateArmor());
            }

            return armors;
        }
    }
}
