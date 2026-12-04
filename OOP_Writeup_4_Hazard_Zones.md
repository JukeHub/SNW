# Object Oriented Programming - Writeup 1 - Transfering Items and Patters

Part of a writeup series showcasing changes/fixes that better implement object oriented programming in Seven Nine Worthy.

This change gave zones a list of hazards. Each hazard overrides only the hook it needs from its parent class. The way the zones affect a bot come from data rather than from conditional statements in `RunController`. Bot frames and hazards interact without knowing the other's subclass.

## What feature was changed

In this object-oriented change to Seven Nine Worthy, we imbued zones on Earth with hazards. Now, travelling into zones has deleterious effects, like damage over time, battery drain over time, or increased movement costs. `Hazard.cs` is a new file that houses an abstract class (`Hazard`) that has values like `Name` and `Description`, and two `virtual` hooks that do nothing and must be overriden by a subclass:

- `EachTurn(Bot)` returns `null`
- `AdjustMoveCost(int)` returns the cost unchanged.

The current subclasses that override each hook (singly) are:

- `BatteryDrain` overrides `EachTurn`, drains `battery` after each action, and is named "Static Field" in `zones.json`.
- `Corrosion` overrides `EachTurn`, deals `damage` after each action, and is named "Floodwater" in `zones.json`.
- `RoughTerrain` overrides `AdjustMoveCost`, adds `ExtraMoveCost` when leaving a zone, and is named "Floodwater" in `zones.json`.

`Zones` own these new hazards. a `Hazards` list was added to `ZoneTemplate`, which is loaded from `zones.json`. And `Build()` copies those hazaeds into every zone it creates. A `Hazard` list was also added to `Zone.cs`, along with two new mehods:

- `MoveCost(bot, cost)` asks a bot for its move cost and then lets the hazard adjust it if needed.
- `ApplyHazards(bot)` runs every hazard's `EachTurn` and collects the lines that report something.

`RunController.cs` was tweaked in a few spots:

- If the bot is still operational after each action, it applies the zone's hazard(s).
- The move mechanic calls/asks `zone.MoveCost(bot, _cost)` instead of the bot only.
- The zone desciption now lists its hazards.

`zones.json` gives every zone a hazards list. For safe zones (none in this current build), that list is empty. The `"type"` field picks the class, just as abilities and frames are loaded.

Files changed:

- data/chassis.json
- data/zones.json
- src/SevenNineWorthy.Console/ConsoleGameView.cs
- src/SevenNineWorthy.Core/Content/ZoneTemplate.cs
- src/SevenNineWorthy.Core/Runs/Zone.cs
- src/SevenNineWorthy.Core/Systems/RunController.cs
- OOP_Writeup_4_Hazard_Zones.md
- src/SevenNineWorthy.Core/Runs/Hazard.cs

## How it worked before

Before adding this Hazards feature, zones were only different in what they had in them (survivors, salvagable items, enemies) and their names / descriptions. These places never actually did anything to the bots themselves. Regardless of the zone they were in, bots spent the same amount of battery and were undamaged by the zone. Leaving the zone always cost the same, and after Feature 3's Bot changes, the only change to that movement cost was based on the bot type. Never the zone they were in.

Before Feature 4's OOP implementation, any changes to zone-leaving costs would have to be mentioned in `RunController.cs` and used in a conditional statement like `if (zone.Name == "Flooded Suburb") bot.SpendBattery(4);`. That would expand the code uncomfortably, especially that more zones with hazards that are added. Leading to a code block in `RunController.cs` that grows in unision with the amount of hazardous zones. Not to mention every added zone would need code in a separate place to be added, increasing likihood of build-breaking mistakes from forgetting to update in several places. Object oriented programming alleviates that.

## What does it mean for OOP?

== New Parent class type ==

This fourth feature adds a different kind of parent class / subclass setup compared to our previous 3 features:

- OOP Feature #1: `Item` has `virtual` methods with actual defaults.
- OOP Feature #2: `Ability` has an `abstract` method every subclass must override.
- OOP Feature #3: `Bot` is an actual base class that's usable on its own.
- OOP Feature #4: `Hazard` is abstract, but has no abstract subclasseses.

Bascially, we're making it so no one can make a plain `Hazard`, which wouldn't really do anything at all, while giving its subsclasses a loose framework from which to override or not override.

== Hooks ==

Hooks, or abstract methods that subclasses "may" override, are simply `virtual` methods that do nothing or return no value. They're different in that abstract `virtual` methods usually require subclasses to override them. `Hazard.cs` features two hooks that subclasses can opt into overriding any number of them, rather than being required to override both: `EachTurn(Bot bot)` and `AdjsutMoveCost(int cost)`. `BatteryDrain` and `Corrosion` override the former while never using the latter, and `RoughTerrain` overrides the latter while never using the former. If we wanted to add a third hook to `Hazard.cs`, we could do so without having to edit all the subclasses. Only the ones that override it. This would be a form of the **open/closed principle** with regards to updating the parent class.

== Zones have hazards, they aren't kinds of hazards ==

We're making it so zones have hazards, rather than a zone being a _kind_ of hazardous zone. The distinction is subtle but really showcases object-oriented design practices. Because we could have done it differently by "subclassing" our zones, but that would have gotten ugly the more complex zones and their hazards became. Let's say we have two subclasses of zones: `FloodedZone` and `RadiatedZone`. If we created a zone with both of those hazards, we would have to create an entirely new zone (i.e. `FloodedRadiatedZone`), and a new zone for every possible combination of zones. And if we're pulling our hazard data from `zones.json`, we can only pull one type to build the hazard. And even if we combined types, like `FloodedRadiatedZone`, that wouldn't be able to then pull hazard info from the two type it's supposed to represent: `FloodedZone` and `RadiatedZone`.

`Zones.cs` having a list of hazards fixes these two problems. A zone can have zero or many hazards, stores them in lists for that zone, that combination comes from `zones.json` and `Zone` remains a single class. This is a prime example of **composition over inheritace** from the learning guide. Conversely, because the `Bot` features added in Feature #3 can only represent one kind of bot (base or subclass), that's a prime example of **inheritance**, and showcases a key distinction: _When an object is only ever one kind of thing, use a subclass. When an object can be any combination of multiple things, use a list._

== Future consideration: Class name -> behavior, Data name -> flavor ==

This isn't something needed for the current iteration of the game, but worth remembering with an example: there is no `StaticField` class, just `BatteryDrain`. We may add a zone down the line that has the same _behavior_ as `StaticField`, but it might be found in a thematically different kind of zone. Like "Degredated Explosives Warehouse" when `BatteryDrain` might be caused by unstable EMP explosives rather than a persistent static field, and might be called `EMPBurst`. It could still drain battery according to the behaviour set forth in `BatteryDrain` and thus use the method, but the data would be changed to `EMPBurst` to match the zone's flavor.

== Two things modifying the same variable: Disconnection and Order is needed ==

`Zone.MoveCost` starts with `bot.MoveCost(cost)`, and if the bot is a Scout, it would then run Scout's override on `bot.MoveCost(cost)`. Only after that would it pass through each hazard's `AdjustMoveCost` and run `RoughTerrain`'s override, if it applies for the specific hazard. They key here is that neither subclass is aware of the other, only `Zone` is aware of both the bot and any hazards. This would allow us to add additional frames and hazards without having the change the other's code.

On the part of order, the math would play out differently if the correct flow of movement cost wasn't adhered to. In this game, we're doing it "Bot computes cost first, then hazard modifies it." A Scout in Floodwater would have a math flow of (2 + 1) / 2 = 1, then + 2 = _3 battery cost_. If done the other way, the Scout bot would halve the flood penalty and wouldn't make sense thematically: (4 + 1) / 2 = _2 movement cost_.

== Responsibility stays where it belongs ==

`RunController` doesn't loop over hazards or even know what any of them do. It calls `ApplyHazards` and prints whatever line it gets back. Zones own hazards. Hazards own its effect. Hazards only apply though after `RunController` checks to see if it's still operational, the check that also decides whether the run ends or not.

Every bot enforces its own limits: it's battery can't go below zero, or above its max health, and health only changes through `TakeDamage`.

`Ability` and `Hazard` have no changing states, either. They're all built from templates in our JSON files in /data.

`ZoneTemplate` owns its hazards (composition), while `Zone` only refers to shared hazards (association).

The only thing this current build doesn't have that would be cool, even though it wouldn't completely work thematically as the game is built, are random hazards. Each `ZoneTemplate` is assigned a specific hazard, and aren't rolled per run like how enemies are.
