using System.Security.Cryptography.X509Certificates;
using Newtonsoft.Json;

namespace SevenNineWorthy.Core
{
    ///<summary>
    /// Something about a zone that works against the bot. Abstract with no abstract members. 
    /// A plain hazard would do nothing, so it can't be made.
    /// Each subclass overrides only what it has. The class is the mechanism. 
    /// The name and description in zones.json are the flavor. 
    /// Hazards hold no changing state, so every visit to a zone can share them.
    /// </summary>
    [JsonConverter(typeof(SubtypeConverter))]
    public abstract class Hazard
    {
        public string Name { get; set; }
        public string Description { get; set; }

        /// <summary>
        /// Runs after every thing a bot does in the zone. Returns a line if something happened.
        /// </summary>
        public virtual string EachTurn(Bot bot) => null;
        
        /// <summary>
        /// Lets the hazard change what it costs to leave. Most don't do this, though.
        /// </summary>
        public virtual int AdjustedMoveCost(int cost) => cost;
    }

    /// <summary>
    /// Takes battery after every action.
    /// </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class BatteryDrain : Hazard
    {
        public int Amount { get; set; }

        public override string EachTurn(Bot bot)
        {
            bot.SpendBattery(Amount);
            return $"{Name}: -{Amount} battery.";
        }
    }

    /// <summary> Takes health after each action. </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class Corrosion : Hazard
    {
        public int Damage { get; set; }

        public override string EachTurn(Bot bot)
        {
            bot.TakeDamage(Damage);
            return $"{Name}: -{Damage} health.";
        }
    }

    /// <summary> Makes leaving the zone cost more. </summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class RoughTerrain : Hazard
    {
        public int ExtraMoveCost { get; set; }
        public override int AdjustedMoveCost(int cost) => cost + ExtraMoveCost;
    }
}