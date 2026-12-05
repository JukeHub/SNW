# Object Oriented Programming - Writeup 2 - Ability Changes

Part of a writeup series showcasing changes/fixes that better implement object oriented programming in Seven Nine Worthy.

## What feature was changed

This update changed how abilities for bot and enemies works. It turned abilities from numbers `RunController` interpreted into objects that act for themselves, thus improving extensibility. `RunController` treats every ability the same way, each ability differs when overriding an abstract method, and new abilities don't need changes in the code that uses them.

While a handful of files changed:

- data/balance.json
- src/SevenNineWorthy.Core/Runs/Ability.cs
- src/SevenNineWorthy.Core/Runs/Bot.cs
- src/SevenNineWorthy.Core/Runs/Enemy.cs
- src/SevenNineWorthy.Core/Systems/RunController.cs

The biggest change was to `Ability.cs`. Ability used to be a plain class with a collection of loosely related values (`Name`, `EnergyCost` and `Power`), and turned into an abstract class with an abstract method: `Use(Bot user, Enemy target)`. From here, we then have 3 subclasses that extend what Ability does:

- `Strike` has `Power` and damages the target equal to power.
- `Stun` has `Turns` and stops the enemy from doing anything for that amount of turns.
- `Repair` has `Amount` and heals the bot for that amount.

`Power` is no longer in the base class because only `Strike` uses it.

`Stun` is now a new state in `Enemy.cs`. This state is tracked by a `StunnedTurns` counter, whose value is only read in by the loader from `balance.json` by creating a `Stun` object, which is then called by `bot.UseAbility(ability, enemy)` then runs `target.Stun(Turns)`. The value lives on the ability `Turns`, and no other class than `Stun` can modify it.

`Bot.cs` has two new things that `Repair` needs, namely `MaxHealth` (so repair can't overheal), and `Repair(amount)`, the method whereby the bot is healed.

`UseAbility` now no longer takes a damage number. It instead takes the target and returns the ability's description.

`RunController.Fight` got a little simpler, no longer applies damage directly, and takes three calls: `bot.UseAbility(ability, enemy)`, `enemyRetaliate()`, and `bot.TakeDamage(taken)`.

`balance.json` received new fields for all these things: `Manipulator Strike` (strike), `Signal Jammer` (stun), and `Field repair` (repair).

## How it worked before

As stated further up, Ability was data, not how actions were done. It only really recorded three values. `bot.UseAbility` just returned `ability.Power`. `RunController.Fight` did all the real work, like deducing damage and calling the enemy's `Attack()` back. So essentially, every ability was just an attack, and didn't really need object orientation. There was no variety to demand it.

To keep the code this way and add abilities, we would have run into the same problem we did with Items. We'd have to lean on conditionals like `if (ability.Kind == "stun") ... else if (ability.Kind == "repair")`, which would have gotten cumbersome real quick. We also couldn't have kept track of stun turns as enemy didn't have a way to track it, nor could we have prevented overhealing as bot didn't have a maximum health value to check against.

## What does it mean for OOP?

Different than what the problem was with `Item`, where you had a default kind of item(`Book`, `Movie`, etc) ... Ability.Use is **abstract**. That's because there really isn't a base kind of ability, or default ability. All the things we added (`Strike`, `Repair`, `Stun`) are all kinds of abilities, but none build off the other. Hence, we use an abstract class that cannot run on its own, and must have all subclasses supply an ability to make use of it.

In a shift to move abilities out of `RunController` and to where it belongs, we're showcasing **polymorphism** and **open/closed** concepts. Thus, `Fight` calls `Use` without knowing whether it's a `Strike` or A `Stun`.

We can also see `encapsulation` in how `Repair` doesn't actually manipulate `user.Health` directly, but instead calls `user.Repair(amount)` and lets the bot enforce its own maximum health. In the same way, `Stun` doesn't manipulate the enemy's stun counter, it instead calls `target.Stun(Turns)` and lets the enemy object determine the stun counter while also making sure it doesn't stack but instead refreshes. Each class protects its own rules.

`Enemy` also uses a **template** method, `Retaliate()`. It calls `Attack()` which is usable by all enemies. It does, however, remain able to be overridden as `Boss` is still a kind of enemy, but hits harder. And a stunned `Boss` still skips its turns, so it doesn't need any `Skip` code in its class. It relies on `Enemy` for that.

And state changes are made in the objects experiencing the change, not the functions/methods making the changes. Abilities now don't hold any changing states, so then bots share the same Ability objects loaded from `balance.json`. And if an enemy is stunned, that stunned count lives in the enemy, which also all get the same state objects when generated from `Spawn()`. If that state change was managed by `Stun`, all enemies would be stunned equally whether they were in the fight or not.
