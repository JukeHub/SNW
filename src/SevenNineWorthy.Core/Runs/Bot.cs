using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace SevenNineWorthy.Core
{
    /// <summary>
    /// A bot frame the orbiter can print. Each entry in chassis.json is a definition.
    /// Build() makes the copy that actually goes down to the surface for one run. 
    /// This class is the standard frame. Subclasses change how a frame behaves.
    /// </summary>
    [JsonConverter(typeof(SubtypeConverter))]
    [JsonObject(ItemRequired = Required.Always)]
    public class Bot
    {
        public string Name { get; set; }
        public string Description { get; set; }
        [JsonProperty] public int Health { get; private set; }
        [JsonProperty] public int Battery { get; private set; }
        [JsonProperty] public List<Ability> Abilities { get; private set; }

        [JsonIgnore] public int MaxHealth {get; private set; }

        /// <summary>What the bot is carrying. Lost with the bot unless transferred to the orbiter.</summary>
        [JsonIgnore] public List<Item> Items { get; private set; } = new List<Item>();

        /// <summary>The activity diagram's "Bot operational?" check.</summary>
        [JsonIgnore] public bool IsOperational => Health > 0 && Battery > 0;

        public Bot Build(int healthBonus, int batteryBonus)
        {
            var bot = (Bot)MemberwiseClone();
            bot.Health += healthBonus;
            bot.MaxHealth = bot.Health;
            bot.Battery += batteryBonus;
            bot.Items = new List<Item>();
            return bot;
        }

        public string Describe() => $"{Name} ({Health} HP, {Battery} battery). {Description}";

        /// <summary>Spends the ability's energy cost and returns the damage dealt.</summary>
        public string UseAbility(Ability ability, Enemy target)
        {
            SpendBattery(ability.EnergyCost);
            return ability.Use(this, target);
        }

        /// <summary>
        /// BAttery to leave the current zone. 
        /// </summary>
        public virtual int MoveCost(BalanceConfig.BatteryCosts cost) => cost.MovePerZone;

        /// <summary>
        /// Battery to send everything carried up to the orbiter. Each item says its own trip costs.
        /// </summary>
        public virtual int TransferCost(BalanceConfig.BatteryCosts cost) => Items.Sum(item => item.TransferCost(cost));

        /// <summary>
        ///  Runs after the bot helps a survivor. Returns a line if something happens
        /// </summary>
        public virtual string AfterHelping() => null;
        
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

    /// <summary>
    /// A light frame. Moving between zones costs half, rounded up.
    /// </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class ScoutBot : Bot
    {
        public override int MoveCost(BalanceConfig.BatteryCosts cost) => (cost.MovePerZone + 1) / 2;
    }

    /// <summary>
    /// A cargo bay on legs. Whatever the load would normally cost to send, it pays half, rounded up.
    /// </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class HaulerBot : Bot
    {
        public override int TransferCost(BalanceConfig.BatteryCosts cost) => (base.TransferCost(cost) + 1) / 2;
    }

    /// <summary>
    /// Built for the people still on Earth. A survivor it helps patches it up in return.
    /// </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class MedicBot : Bot
    {
        public int SelfRepair { get; set; }

        public override string AfterHelping()
        {
            int restored = Repair(SelfRepair);
            return restored > 0 ? $"The survivor returns the favor: +{restored} health." : null;
        }
    }
}
