using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace The_Big_Adventure.entities.baseEntity
{
    public abstract class Character
    {
        public readonly string Name;

        protected int Health;
        protected int MaxHealth;

        protected int Level;

        public Character(string Name, int Level)
        {
            this.Name = Name;
            this.Level = Level;
        }

        protected void resetHealth(int newMaxHealth)
        {
            this.MaxHealth = this.Health = newMaxHealth;
        }

        public void TakeDamage(int damage)
        {
            this.Health -= damage;

            if (this.Health < 0) this.Health = 0;
        }

        public void Heal(int amount)
        {
            this.Health += amount;
            if (this.Health > this.MaxHealth) this.Health = this.MaxHealth;
        }

        public int GetHealth()
        {
            return this.Health; 
        }

        public int getMaxHealth()
        {
            return MaxHealth;
        }

        public int GetLevel()
        {
            return this.Level; 
        }
    }
}
