using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gamee
{
    public class Hero : Character
    {
        private int healCooldown = 0;

        public Hero(string name, int health, int minDamage, int maxDamage, int critChance, int missChance)
            : base(name, health, minDamage, maxDamage, critChance, missChance) { }

        public string NormalAttack(Character target)
        {
            return Attack(target);
        }

        public string PowerAttack(Character target)
        {
            int originalMissChance = MissChance;
            MissChance += 20;
            string result = Attack(target);
            MissChance = originalMissChance;
            return "💥 Power Attack! " + result;
        }

        public string Heal()
        {
            if (healCooldown > 0)
            {
                return "❌ You can't heal yet! Wait " + healCooldown + " more turns.";
            }

            int healAmount = rand.Next(15, 30);
            Health += healAmount;
            if (Health > 100) Health = 100;

            healCooldown = 3; // Set cooldown to 3 turns
            return $"💖 {Name} heals for {healAmount} HP!";
        }

        public void ReduceCooldown()
        {
            if (healCooldown > 0) healCooldown--;
        }
    }
}