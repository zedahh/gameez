using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace gamee
{
    public class Character
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int MinDamage { get; set; }
        public int MaxDamage { get; set; }
        public int CriticalChance { get; set; }
        public int MissChance { get; set; }
        protected Random rand = new Random();

        public Character(string name, int health, int minDamage, int maxDamage, int critChance, int missChance)
        {
            Name = name;
            Health = health;
            MinDamage = minDamage;
            MaxDamage = maxDamage;
            CriticalChance = critChance;
            MissChance = missChance;
        }

        public virtual string Attack(Character target)
        {
            
            if (rand.Next(100) < MissChance)
            {
                return $"{Name} missed the attack!";
            }

            int damage = rand.Next(MinDamage, MaxDamage + 1);

            
            bool isCritical = rand.Next(100) < CriticalChance;
            if (isCritical)
            {
                damage *= 2;
            }

           
            target.Health -= damage;
            target.Health = Math.Max(0, target.Health); 

            return isCritical ? $"{Name} lands a CRITICAL HIT for {damage} damage!"
                             : $"{Name} attacks for {damage} damage!";
        }
    }
}