using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using The_Big_Adventure.entities.baseEntity;

namespace The_Big_Adventure.entities
{
    public class Player : Character
    {
        int Power;
        int Endurance;
        int Agility;
        int IQ;

        double criticalChance;

        int Mana;
        int MaxMana;

        int Money;
        int Experience;
        int ExpirienceCup;

        Weapon weapon = null;
        Armor armor = null;

        public Player(string Name, int Power, int Endurance, int Agility, int IQ) : base(Name, 1)
        {
            this.Power = Power;
            this.Endurance = Endurance;
            this.Agility = Agility;
            this.IQ = IQ;

            this.resetHealth(this.Endurance * 10);
            this.Mana = this.MaxMana = this.IQ * 5;

            this.criticalChance = this.Agility * 0.5;

            this.Money = 100;
            this.Experience = 0;
            this.ExpirienceCup = 1000;
        }

        //екіпіровка
        public void EquipWeapon(Weapon newWeapon)
        {
            this.weapon = newWeapon;
        }

        public void EquipArmor(Armor newArmor)
        {
            this.armor = newArmor;
        }

        public Weapon GetEquippedWeapon()
        {
            return this.weapon; 
        }

        public Armor GetEquippedArmor()
        {
            return this.armor;
        }

        //бій

        Random rand = new Random();
        public void AttackEnemy(Enemy enemy)
        {
            int damage = this.Power;

            if (this.weapon != null)
            {
                damage += this.weapon.getAttack();
            }

            if (rand.Next(0, 100) < this.criticalChance)
            {
                damage *= 2;
            }

            enemy.TakeDamage(damage);
        }

        //мана
        public bool UseMana(int amount)
        {
            if (this.Mana >= amount)
            {
                this.Mana -= amount;
                return true;
            }
            return false;
        }

        public void RestoreMana(int amount)
        {
            this.Mana += amount;
            if (this.Mana > this.MaxMana) this.Mana = this.MaxMana;
        }

        //досвід
        public void AddExperience(int amount)
        {
            this.Experience += amount;

            while (this.Experience >= this.ExpirienceCup)
            {
                this.Experience -= ExpirienceCup;
                LevelUp();
            }
        }

        private void LevelUp()
        {
            this.Level++;
            this.MaxHealth += 20;
            this.MaxMana += 10;
            this.Power += 5;
            this.Health = this.MaxHealth;
            this.Mana = this.MaxMana;
            this.ExpirienceCup *= 2;
        }

        //грошіііі
        public int GetMoney()
        {
            return this.Money; 
        }

        public void AddMoney(int amount)
        {
            this.Money += amount;
        }

        public bool SpendMoney(int amount)
        {
            if (this.Money >= amount)
            {
                this.Money -= amount;
                return true;
            }
            return false;
        }

        public bool BuyAndEquip(Item item)
        {
            if (SpendMoney(item.getPrice()))
            {
                if (item is Weapon weapon) EquipWeapon(weapon);

                if (item is Armor armor) EquipArmor(armor);

                return true;
            }
            return false;
        }
    }
}
