# Object Oriented Programming - Writeup 1 - Transferring Items and Patterns

Part of a writeup series showcasing changes/fixes that better implement object oriented programming in Seven Nine Worthy.

## What feature was changed

This update introduced a per-item cost with regards to sending items back up to the orbiter, and a difference in cost whether it was a physical item (3 batter) or a digital pattern (1 battery.)

Files changed:

- data/balance.json
- orbiter.save.json
- src/SevenNineWorthy.Core/Content/BalanceConfig.cs
- src/SevenNineWorthy.Core/Items/Item.cs
- src/SevenNineWorthy.Core/Items/Pattern.cs
- src/SevenNineWorthy.Core/Runs/Bot.cs
- src/SevenNineWorthy.Core/Systems/RunController.cs

First thing adjusted represented data, and no logic. `balance.json` and `BatteryCosts` in `BalanceConfig.xs` changed `transfer` and its value of 4 into `transmit` (1) and `launchPod` (3). They total the same if both are sent, but you're no longer spending 4 battery if only a pattern is sent.

`Pattern.cs` then overrides both to return the cost of 1 and the word "signal", which identifies a pattern that can be transmitted more cheaply. `Material`, `Book`, `Music` and `Movie` aren't changed, and thus keep the default transfer value of 3. So depending on the object, the transfer value is set accordingly.

Then, `Bot.cs` gets a new method (`TransferCost`) that sums everything being transferred to properly determine much battery is required for varying objects. `RunController.cs` was then changed to call that dynamic total instead of the original flat cost. Once to price out the menu option, and another time to spend the actual battery accordingly. Then, a transfer report is printed so the player can view how things were sent to the orbiter.

## How it worked before

So other than transfer costs being the same (4) regardless of what was being sent (physical item or digital pattern), the other thing that changed was what owned, or controlled, that value. When it was a flat cost, it was owned by the system in general and the transfer coast was applied to everything uniformly. Thus, it was not owned by any of the distinct objects. The items knew (and dictated) nothing about the transfer process, and so didn't really showcase any tenets of OOP. So "what costs what to send" lived only with the system, not the objects being sent.

Before these changes, `RunController` would need some sort of conditional like `if (item is Pattern) cost = 1; else cost = 3` to determine the cost, leaving the values to keep living in and being determined by the controller. Not the objects themsevles. Every addition of an object with a different cost would require refactoring at the conditional, which could get ugly as more things are added and the code connection between `RunController` and object cost is forgotten. This change makes it so the cost lives with and is controlled by the object itself, and `RunController` now just reads and totals those cost values when needed.

## What does it mean for OOP?

The main thing this change adopts is **\*polymorphism**. Using `virtual` (similar to `override` in C++ and Java) lets the subclass to either adopt the base class as it's written, or replace it depending on the object's actual type: `Item` or `Pattern`. Stays `Item` if `Item`, or if it's a `Pattern`, the `Pattern` override runs. This way, the `RunController` doesn't need to know what it is, it just takes the value it's given.

This kind of change above also makes it so the software is now **"tell, don't ask."** The previous version had `RunController.Transfer` doing the work of asking "what type are you" then doing the conditional check to determine cost. Now, the controller just asks the object to report its cost and lets the item/object answer, which opens the controller up to much easier extension. This kind of change trusts the object reporting the cost entirely, and is a strong tenet of Object Oriented Programming. (The code regarding `Enemy` and `Boss` was originally like the before code for `Item`, based on conditionals, but the Fable 5.2 refactor seems to have done this change already, where it didn't with Transfer costs).

This also adopts the **open/closed principle**, which means that code should be open for extension, but closed to modification. We changed `Item` by adding to it, and changed `Pattern` by adding an override, but the thing that uses these items (`RunController.Transfer`) looks the same as before, and is as generalized as before. As I mentioned before, about adding new items being a problem, this makes it less so. If we add an object type (I don't know... a super duper heavy mineral with a higher transfer cost), we would just need to write a new subclass and override. We wouldn't have to rewrite any code in `RunController.Transfer` at all!
