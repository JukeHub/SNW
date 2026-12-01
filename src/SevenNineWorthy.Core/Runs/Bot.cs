using System;
using System.Collections.Generic;
using System.Linq;

namespace SevenNineWorthy.Core
{
    /// <summary>The printed bot sent down to Earth for one run.</summary>
    public class Bot
    {
        public int Health { get; private set; }
        public int MaxHealth {get; }
        public int Battery { get; private set; }
        public List<Ability> Abilities { get; }

        /// <summary>What the bot is carrying. Lost with the bot unless transferred to the orbiter.</summary>
        public List<Item> Items { get; } = new List<Item>();

        public Bot(int health, int battery, IEnumerable<Ability> abilities)
        {
            Health = health;
            MaxHealth = health;
            Battery = battery;
            Abilities = new List<Ability>(abilities);
        }

        /// <summary>The activity diagram's "Bot operational?" check.</summary>
        public bool IsOperational => Health > 0 && Battery > 0;

        /// <summary>Spends the ability's energy cost and returns the damage dealt.</summary>
        public string UseAbility(Ability ability, Enemy target)
        {
            SpendBattery(ability.EnergyCost);
            return ability.Use(this, target);
        }

        /// <summary>
        /// Battery to send everything carried up to the orbiter. Each item says its own trip costs.
        /// </summary>
        public int TransferCost(BalanceConfig.BatteryCosts cost) => Items.Sum(item => item.TransferCost(cost));

        public void SpendBattery(int amount) => Battery = Math.Max(0, Battery - amount);

        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

        /// <summary>
        /// Restores health, up to a maximum of MaxHealth. Returns how much was actually restored.
        /// </summary>
        public int Repair(int amount)
        {
            int before = Health;
            Health = Math.Min(MaxHealth, Health + amount);
            return Health - before;
        }
    }
}
