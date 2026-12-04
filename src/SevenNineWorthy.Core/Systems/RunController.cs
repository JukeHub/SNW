using System;
using System.Collections.Generic;
using System.Linq;

namespace SevenNineWorthy.Core
{
    /// <summary>
    /// The bottom half of the activity diagram: one run on the surface, from de-orbit to end.
    /// Menus and sequencing only; the Run, Zone, Bot and Enemy do the work. Nothing reaches
    /// the orbiter unless the bot transfers it (contacts are radioed up as they are made).
    /// </summary>
    public class RunController
    {
        private readonly IGameView _view;
        private readonly IInputSource _input;
        private readonly BalanceConfig.BatteryCosts _cost;

        public RunController(IGameView view, IInputSource input, BalanceConfig balance)
        {
            _view = view;
            _input = input;
            _cost = balance.Battery;
        }

        public void Play(Run run, Orbiter orbiter)
        {
            var bot = run.Bot;
            _view.ShowText($"Bot de-orbiting. (run seed {run.Seed})");
            _view.ShowText(DescribeZone(run.AdvanceZone()));

            while (!run.IsOver)
            {
                _view.ShowText($"Zone {run.ZoneIndex} | {bot.Name}: {bot.Health}/{bot.MaxHealth} HP, {bot.Battery} battery | Carrying: {(bot.Items.Count == 0 ? "nothing" : Plural(bot.Items.Count, "item"))}");

                var actions = AvailableActions(run, orbiter);
                var options = actions.Select(a => a.Option).ToList();
                options.Add(new MenuOption('I', "Check inventory (free)"));
                options.Add(new MenuOption('S', "Self destruct (ends the run; anything not transferred is lost)"));

                char choice = Prompt.Choose(_view, _input, "What does the bot do?", options);

                // Looking costs no time: no hazards fire, and the bot can't have stopped working.
                if (choice == 'I')
                {
                    _view.ShowText(DescribeInventory(bot));
                    continue;
                }
                if (choice != 'S')
                    actions.First(a => a.Option.Key == choice).Perform();

                    // Whatever the zone is like keeps working on the bot after each thing it does.
                    if (bot.IsOperational)
                        foreach (var line in run.Zones.Last().ApplyHazards(bot))
                            _view.ShowText(line);

                // "Bot operational?" No, or the player chose to self destruct: the run ends, the same way either way.
                if (choice == 'S' || !bot.IsOperational)
                {
                    run.End();
                    _view.ShowText($"The bot's signal is gone. Run over after {Plural(run.ZoneIndex, "zone")}. " +
                                   "Only what it transferred made it home.");
                }
            }
        }

        /// <summary>Every choice the bot can afford right now, numbered in order.</summary>
        private List<(MenuOption Option, Action Perform)> AvailableActions(Run run, Orbiter orbiter)
        {
            var bot = run.Bot;
            var zone = run.Zones.Last();
            var actions = new List<(MenuOption, Action)>();
            void Offer(string label, int cost, Action perform)
            {
                if (bot.Battery >= cost)
                    actions.Add((new MenuOption((char)('1' + actions.Count), $"{label} ({cost} battery)"), perform));
            }

            foreach (var action in zone.ListActions())
            {
                switch (action)
                {
                    case ZoneAction.Salvage:
                        Offer("Salvage", _cost.Salvage, () => Salvage(bot, zone));
                        break;
                    case ZoneAction.Fight:
                        var enemy = zone.LivingEnemies.First();
                        foreach (var ability in bot.Abilities)
                            Offer($"Fight {enemy.Name} with {ability.Name}", ability.EnergyCost, () => Fight(bot, enemy, ability));
                        break;
                    case ZoneAction.Help:
                        var survivor = zone.Survivors[0];
                        Offer($"Help {survivor.Name}", _cost.HelpSurvivor, () => Help(bot, zone, survivor, orbiter));
                        break;
                }
            }

            if (bot.Items.Count > 0)
                Offer("Transfer loot to the orbiter", bot.TransferCost(_cost), () => Transfer(bot, orbiter));

            int moveCost = zone.MoveCost(bot, _cost);
            Offer("Move to a new zone", moveCost, () =>
            {
                bot.SpendBattery(moveCost);
                _view.ShowText(DescribeZone(run.AdvanceZone()));
            });

            return actions;
        }

        private void Salvage(Bot bot, Zone zone)
        {
            bot.SpendBattery(_cost.Salvage);
            bot.Items.AddRange(zone.Items);
            _view.ShowText("The bot picks through what's left. Found:\n" + DescribeAll(zone.Items));
            zone.Items.Clear();
        }

        /// <summary>One exchange. Bot uses ability, surviving enemy attacks.</summary>
        private void Fight(Bot bot, Enemy enemy, Ability ability)
        {
            string result = bot.UseAbility(ability, enemy);
            if (enemy.IsDefeated)
            {
                _view.ShowText($"{result}. {enemy.Name} goes still.");
                return;
            }

            int taken = enemy.Retaliate();
            bot.TakeDamage(taken);
            _view.ShowText(taken == 0 
                ? $"{result}. {enemy.Name} ({enemy.Health} HP left) doesn't strike back."
                : $"{result}. {enemy.Name} ({enemy.Health} HP left) hits back for {taken}.");
        }

        private void Help(Bot bot, Zone zone, Survivor survivor, Orbiter orbiter)
        {
            bot.SpendBattery(_cost.HelpSurvivor);
            zone.Survivors.Remove(survivor);
            orbiter.AddContact(survivor, zone);
            _view.ShowText($"The bot stays a while with {survivor.Name}: hauling, patching, mostly listening. " +
                           "Their name goes into the orbiter's contacts.");
            string extra = bot.AfterHelping();
            if (extra != null) _view.ShowText(extra);
        }

        private void Transfer(Bot bot, Orbiter orbiter)
        {
            bot.SpendBattery(bot.TransferCost(_cost));
            _view.ShowText("Safe on the orbiter:\n" + string.Join("\n", bot.Items.Select(i => $"- {i.Describe()} (by {i.TransferRoute()})")));
            foreach (var item in bot.Items)
                orbiter.Store(item);
            bot.Items.Clear();
        }

        private static string DescribeZone(Zone zone)
        {
            var lines = new List<string> { $"== {zone.Name} ==", zone.Description };
            lines.AddRange(zone.Enemies.Select(e => $"Hostile: {e.Name} ({e.Health} HP). {e.Description}"));
            lines.AddRange(zone.Survivors.Select(s => $"Survivor: {s.Name}. {s.Need}"));
            lines.AddRange(zone.Hazards.Select(h => $"Hazard: {h.Name}. {h.Description}"));
            return string.Join("\n", lines);
        }

        private static string DescribeAll(List<Item> items) => string.Join("\n", items.Select(i => "- " + i.Describe()));

        /// <summary>What the bot is carrying, how each thing would travel home, and what sending it all would cost.</summary>
        private string DescribeInventory(Bot bot)
        {
            if (bot.Items.Count == 0)
                return "The bot's cargo bay is empty.";

            return $"Cargo ({Plural(bot.Items.Count, "item")}, {bot.TransferCost(_cost)} battery to send home):\n" +
                   string.Join("\n", bot.Items.Select(i => $"- {i.Describe()} (by {i.TransferRoute()})"));
        }

        private static string Plural(int count, string noun) => $"{count} {noun}{(count == 1 ? "" : "s")}";
    }
}
