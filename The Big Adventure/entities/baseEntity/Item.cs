using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace The_Big_Adventure.entities.baseEntity
{
    public abstract class Item
    {
        private int id;
        private static int idCounter = 1;

        public readonly string Name;
        protected int Price;

        protected int Value;

        public Item(string Name, int Price, int Value)
        {
            this.id = idCounter++;

            this.Name = Name;
            this.Price = Price;
            this.Value = Value;
        }

        public int getId()
        {
            return this.id; 
        }

        public int getPrice()
        {
            return this.Price;
        }

        public void setPrice(int newPrice)
        {
            if (newPrice >= 0)
            {
                this.Price = newPrice;
            }
        }

        public int getValue()
        {
            return this.Value; 
        }

        public string getName()
        {
            return this.Name;
        }
    }
}
