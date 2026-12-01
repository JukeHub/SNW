using Newtonsoft.Json;

namespace SevenNineWorthy.Core
{
    /// <summary>
    /// Something a bot can do in a fight. Each kind is a subclass that decides what Use does.
    /// The "type" field in balance.json says which kind to build.
    /// Abilities hold no state that changes, so every bot can share the same instances.
    /// </summary>
    [JsonConverter(typeof(SubtypeConverter))]
    public abstract class Ability
    {
        public string Name { get; set; }

        /// <summary>Battery spent each time it is used.</summary>
        public int EnergyCost { get; set; }

        /// <summary>
        /// Does this ability's work once. The bot has already paid EnergyCost. Returns what happened as one line.
        /// </summary>
        public abstract string Use(Bot user, Enemy target);
    }

    /// <summary>
    ///  Hit the enemy.
    /// </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class Strike : Ability
    {
        public int Power { get; set; }

        public override string Use(Bot user, Enemy target)
        {
            target.TakeDamage(Power);
            return $"{Name} hits {target.Name} for {Power}.";
        }
    }

    /// <summary>
    /// Stops the enemy from taking any actions for a certain number of turns.
    /// </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class Stun : Ability
    {
        public int Turns { get; set; }

        public override string Use(Bot user, Enemy target)
        {
            target.Stun(Turns);
            return $"{Name} stuns {target.Name}. It cannont do anything for {Turns} turn(s).";
        }
    }

    /// <summary>
    /// Repairs the bot during the fight. The enemy still gets to act.
    /// </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class Repair : Ability
    {
        public int Amount { get; set; }

        public override string Use(Bot user, Enemy target)
        {
            int restored = user.Repair(Amount);
            return $"{Name} repairs the bot for +{restored} health.";
        }
    }
}
