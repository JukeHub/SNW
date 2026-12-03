# Object Oriented Programming - Writeup 3 - The Bot Builder

Part of a writeup series showcasing changes/fixes that better implement object oriented programming in Seven Nine Worthy.

## What feature was changed

This feature made bots and their differing frames defined by data, able to be copied off that data, and choosable by the player. Each frame has different benefits and changes how runs are played. Cheaper moving, cheaper transfer and self healing for helping survivors. a bot now is just a base class, and extensions / modifications of that base bot modifies gameplay overall. So bots are no longer single, fixed things. They're choosable.

Files added/changed:

- OOP_Writeup_3_The_Bot_Builder
- data/balance.json
- data/chassis.json
- src/SevenNineWorthy.Core/Content/BalanceConfig.cs
- src/SevenNineWorthy.Core/Content/GameData.cs
- src/SevenNineWorthy.Core/Persistent/Orbiter.cs
- src/SevenNineWorthy.Core/Runs/Bot.cs
- src/SevenNineWorthy.Core/Systems/GameEngine.cs
- src/SevenNineWorthy.Core/Systems/RunController.cs

`Bot.cs` does two things now. It describes the bot sent to the surface on the current run, and that description is loaded by `Bot.cs` from `chassis.json`. It now has two new variables: `Name` and `Description`. `[JsonProperty]` was added to existing variables `Health`, `Battery`, and `Abilities` so they cna be loaded from `chassis.json`. `Build()` now clones one of several bot definitions from `chassis.json` rather than creating a stadard bot like before. `MoveCost` and `TransferCost` became `virtual` and can now be overriden by varying new bot frames.

`ScoutBot` - overrides `Movecost`, cutting moving costs by half.
`HaulerBot` - overrides `TransferCost`, cutting item transfer costs by half.
`MedicBot` - overrides `AfterHelping`, allowing helped survivors to patch up the bot.

The bot's data has also moved. `chassis.json` was created to house all data for varying bots, and allowed the removal of the entire `startingBot` block from `balance.json`. `StartingBotSettings` was also no longer needed in `BalanceConfig.cs`, and `GameData.cs` now loads and checks `chassis.json`. And instead of having the orbiter build the bot itself, `Orbiter.StartRun` now calls `chassis.Build(...)` with the user's input on which bot to build. `RunController.cs` was also tweaked a little bit to account for varying bot costs, names, and max healths, and is now able to handle `bot.AfterHelping()` properly.

## How it worked before

Before, the game only used one kind of bot. There was no user choice, and the orbiter handled it's build directly in `StartRun` by calling `newBot(...)` . Its stats lived in the `startingBot` block in `balance.json` and `RunController` owned and managed the movement cost for said stating bot. And the user had no choice of bot, reducing interactive-ness. And even if we wanted to give that interactive-ness, we would have done things like make bots move differently, but we would have had to insert new/additional values in the `startingBot` block, and add conditional statements like `if (botKind = "scout") cost = 1` to `RunController`. And we couldn't have done anything like the `SelfRepair` feature found in the `MedicBot` because there was no related base value to modify or use in conditional statements.

## What does it mean for OOP?

1. This commit adds three ways to override a single parent class, one per subclass. In writeup 1, we made a virtual class that was only overriden once. This time we have a virtual class and three ways to show how override works.

   `ScoutBot.MoveCost` replaces the parent's formula with a new formula.
   `HaulerBot.TransferCost` extends `base.Transfercost(cost)` and then just halves the total.
   `MedicBot.AfterHelping` add a whole new feature altogether.

2. `Bot` is a concrete class, as opposed to writeup 2's abstract `Ability` class. `Bot` has an entirely usable default class (the original form of the bot, now refered to as `"type": "bot"` in `chassis.jason`), while `Ability` couldn't exist without first being overriden. This new version asks whether the parent class will be the shape used in a run, or will it be a shared shape for one of the subclasses?

3. We've set up a prototype pattern, where `chassis.json` loads four definition objects, a user picks one, and `Build()` copies the chosen one for each run. This is similar in other places in my program, like `Item.Copy()` for patterns and `Enemy.Spawn()` for zone enemies. `var bot = (Bot)MemberwiseClone();` in `Bot.cs` creates a shallow copy used for the currenty run, with which the overrides travel. Variable changes to this copy don't affect some referrenced master copy, and this bot thus lives only in this run. Becuase of this, `Build()` has to decide what's shared. It gives each new bot an empty list (collected items either stay with a dead bot on earth or with the orbiter) but `Abilities` are shared will all bots of the same type.

4. We moved construction of bots away from the Orbiter and to where it belongs: `chassis.json`. The orbiter asks the chassis to build itself and `chassis.json` only supplies the bonuses the orbiter owns. Choosing a specific frame works like a factory now. The data says which frames exist, the classes say how each behaves, and the code connecting them doesn't care what type of frame it is. It works anyway.

5. **Encapsulation!** Using `[JsonProperty]` on a variable with `private set` means that the JSON loader can set `Health` and `Battery` when it reads it from `chassis.json` but no game code can, unless health is changed with `TakeDamage` or `Repair`, and battery values only through `SpendBattery`.

6. **Subsitutability.** If any of the code expects to take a `Bot`, it can take a frame set out in `chassis.json`. All of the code that takes a `Bot` never checks which kind. And it doesn't need to. `Repair` calls `user.Repair(...)` and it works the same whether it's a Medic frame or a Scout frame. The is an example of **Liskov Substitution**, where a subclass must be equally usable as its parent class without it affecting any called methods/functions. This is because all 3 of the subclasses either add or adjust its parents behavior. They never break the promise it sets as a parent class.
