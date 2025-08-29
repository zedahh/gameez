using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gamee
{
    public class Enemy : Character
    {
        public Enemy(string name, int health, int minDamage, int maxDamage, int critChance, int missChance)
            : base(name, health, minDamage, maxDamage, critChance, missChance) { }

        public string AIAction(Character target)
        {
            int choice = rand.Next(100);

            if (Health < 30 && choice < 50)  
            {
                return Heal();
            }
            else if (target.Health < 25 && choice < 70)  
            {
                return "💀 Enemy uses a POWER ATTACK! " + Attack(target);
            }
            else  
            {
                return Attack(target);
            }
        }

        private string Heal()
        {
            int healAmount = rand.Next(15, 30);
            Health += healAmount;
            if (Health > 100) Health = 100;  
            return $"💀 Enemy heals for {healAmount} HP!";
        }
    }
}