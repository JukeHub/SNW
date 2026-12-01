using System;
using Newtonsoft.Json;

namespace SevenNineWorthy.Core
{
    [JsonConverter(typeof(SubtypeConverter))]
    [JsonObject(ItemRequired = Required.Always)]
    public class Enemy
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Health { get; set; }
        public int Damage { get; set; }

        [JsonIgnore]
        public bool IsDefeated => Health <= 0;

        /// <summary>Returns the damage this enemy deals in one exchange.</summary>
        public virtual int Attack() => Damage;

        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

        /// <summary>
        /// Turns this enemy will lose to a stun. Set during a fight, never read from enemies.json
        /// </summary>
        [JsonIgnore]
        public int StunnedTurns { get; private set; }

        /// <summary>
        /// Additional stuns don't stack. It just resets the stun length. 
        /// </summary>
        public void Stun(int turns) => StunnedTurns = Math.Max(StunnedTurns, turns);

        /// <summary
        /// The enemy's action in one exchange. Nothing while stunned, otherwise Attack().
        /// (This will change as my intent is for enemies to have more abilities
        /// than simple attacks down the line.)
        /// Every enemy obeys the stun in the same way.
        /// What differs is Atack, which Boss overrides.
        /// </summary>
        public int Retaliate()
        {
            if (StunnedTurns > 0)
            {
                StunnedTurns--;
                return 0;
            }
            return Attack();
        }

        /// <summary>A fresh enemy for a zone, so the definition in GameData is never the one that gets hurt.</summary>
        public Enemy Spawn() => (Enemy)MemberwiseClone();
    }

    /// <summary>A tougher enemy that hits harder than its base damage.</summary>
    [JsonObject(ItemRequired = Required.Always)]
    public class Boss : Enemy
    {
        public double Multiplier { get; set; }

        public override int Attack() => (int)(base.Attack() * Multiplier);
    }
}
