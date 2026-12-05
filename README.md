# Seven Nine Worthy

A text-based roguelite crawler with a cozy-apocalypse theme.

## Final Project intent

My aim was to use this project to:

- **1.** create a simple, terminal-based game in C#
- **2.** use that process to expand on my knowledge of C, C++ and Java to learn C#, and
- **3.** determine whether AI can be used as a meaningful way to actually learn to code.

To begin, I used Claude AI to create a rough draft of Seven Nine Worthy. My plan was to expand on that draft with hand-written, object-oriented feature additions while consulting with AI about questions and asking for clarification/explanation, and then documenting these updates with feature writeups that explain what was done, how the code worked before, and how the change relates to object-oriented programming.

Project AI workflow then maps as:

- _Full AI use (base draft) ->_
- _AI-assisted code written by hand (OOP feature implementation) ->_
- _fully human study, breakdown, and analysis (feature writeups)._

## How I worked through this final project.

I created the first draft of Seven Nine Worthy by prompting Claude with the following design brief: [CLAUDE.md](CLAUDE.md). It was a simple and rough game at that moment as my **Requirements Document** & **Use Case Diagram** were the only design documents at the time.

After completing my **Class Diagram** and **Activity Diagram**, I was ready to refactor that first draft, and Claude's more powerful Fable 5.2 was available as a trial trial for a short time. Adding my Class and Activity diagrams as design documents, I had Fable 5.2 refactor SNW to meet the design patterns set forth by all my diagrams.

At this stage I was done letting Claude write any of SNW's code. My intent was to only use Claude as a chatbot as I further developed the game by adding features that expanded on the game's object-oriented design. I chose four elements of the game that had little to no object-oriented features for the C# learning phase:

- OOP Feature #1: Transferring `Item` and `Pattern` back to the orbiter.
- OOP Feature #2: Expanding from simple attacks by adding an `Ability` feature.
- OOP Feature #3: Creating a `Bot` builder and adding different bot frames.
- OOP Feature #4: Adding `Hazard` features to zones that effect bots.

After familiarizing myself with the [C# Learning Guide](C%23_A_Learning_Guide.md), Claude developed for me using Object-Oriented Design as a tentpole and against the first draft of SNW, I took to implement the above features. Through each feature implementation, Claude acted as a tutor and answered my questions about C# context, syntax, and convention.

My intent was to self teach C# with Claude AI as support. My intent was **not** to copy paste code. All code for features 1-4 were hand written, by me. After implementing each feature, I would write up what we did and what I learned in an attempt to deepen my understanding of the C# code I just wrote, and the object-orientation they added to the game. Those feature writeups are linked below:

- [OOP Writeup 1 - Transferring Items and Patterns](OOP_Writeup_1_Transfering_Items_and_Patterns.md)
- [OOP Writeup 2 - Ability Changes](OOP_Writeup_2_Ability_changes.md)
- [OOP Writeup 3 - The Bot Builder](OOP_Writeup_3_The_Bot_Builder.md)
- [OOP Writeup 4 - Hazard Zones](OOP_Writeup_4_Hazard_Zones.md)

There's a lot about C# that's very similar to C, C++ and Java. However, there are a few syntactic features (like `_view`) or shortcut conventions (like `{ get; set; }`) that really confused me and took getting used to.

## My observations through development

In short, this whole final project was a wonderful way to learn how to code in C# without having an actual class, and while having a sort of AI tutor on my side. However, I believe learning C# (or any language) this way **requires** a desire to learn and a strong foundation in self growth. If I can't code without AI, and I can't always have AI ... what's the point? Someone had told me about an interesting [study from 2024](https://arxiv.org/abs/2409.09047) that pitted desire to learn against increased understanding, and I think there's something to this. For students who actually want to learn, this is a fantastic tool. But for those who simply want answers to copy/paste, AI is undeniably a huge detriment.

I feel like I also deepened my knowledge of implementation code through an object oriented lens. But that's already a topic that UNCC has done a consistent job of threading through most of my courses already, especially at this late stage of acquiring my degree.

However, I have made some pretty strong opinions about AI and its involvement in game development. Namely, I feel it has little to no place outside of using it to self teach a language.

Firstly, I believe the act of making a game is a near wholly creative venture. Much separated from the time spent creating functional software, like banking or healthcare apps, where the program solving a problem is the end goal. Games are no different than reading a book or watching a movie. Sure, you're experiencing a story, but the story means almost nothing if the storyteller is no longer involved. If the lens of their experience isn't shaping and molding every feature of what makes the game unique, be it art or story or even the coyote time you coded into your game, then what's the point? Art then is no longer a form of connection that makes us feel less lonely in the world. When it's non-human AI that's doing the creating, it's no longer a conversation between creator and consumer. We're essentially playing along with the game creator while we play their game. And in this bond, the AI is incapable to serve as story teller. We cannot share with it. It instead serves as a polling machine telling us what code is most common, what art is most used, what stories are most felt. Without actually doing the feeling.

I'll get off my soapbox, but I am optimistic a balancing of expectations in software design will shake into place. We've done so for millenia, and this is no different.

I do want to share the two videos below I find interesting. They're related to AI and its impact on creative endeavors, and gaming in specific. One speaks to AI diluting our creative efforts in general, and the other celebrates the humanity we inject in our games.

[This AI Company Is Ripping Us Off](https://youtu.be/_Jm620Z6wyo?is=f5lV7ah9izB7CNuo)

[I Don't Care If AI Steals My Game](https://youtu.be/TDjW515EfbA?is=zLalhm0DvRwUNkUS)

And now that I think about it, maybe our banking apps need less AI and more humanity baked into their design.

## Requirements

- .NET 10 SDK (`dotnet --list-sdks` should show a `10.` version)

## Layout

- `src/SevenNineWorthy.Core` — all game logic (netstandard2.0, no host IO; Unity-safe).
- `src/SevenNineWorthy.Console` — terminal front-end: `Program.cs` plus the `IGameView`, `IInputSource` and `ISaveStore` implementations.
- `data/` — content (`zones`, `enemies`, `patterns`, `upgrades`, `chassis`, `starting_media`) and tunables (`balance.json`). Edit these without recompiling.

The model follows the class diagram, extended with three small class families: bot frames (`ScoutBot`, `HaulerBot`, `MedicBot`), abilities (`Strike`, `Stun`, `Repair`) and zone hazards (`BatteryDrain`, `Corrosion`, `RoughTerrain`). Each class owns its own behavior. `GameEngine` and `RunController` hold only menus and sequencing, following the activity diagram.

## Run

From the repository root:

```bash
dotnet run --project src/SevenNineWorthy.Console
```

Options go after a separate `--`, which tells `dotnet` the rest is for the game:

```bash
dotnet run --project src/SevenNineWorthy.Console -- --seed 42
```

- `--data DIR` — content directory (default `data`)
- `--save FILE` — save file (default `orbiter.save.json` in the current directory)
- `--seed N` — use this seed for every run, to reproduce one exactly

Only the orbiter is saved. A run in progress is lost if you quit mid-run. The save file is not tracked by git, so each machine keeps its own.

## How to play

You run an orbiter above a quiet Earth. Between runs you look after the orbiter; during a run you control one printed bot on the surface. Every choice is a single key.

### On the orbiter

- **Launch** — print a bot (costs materials) and send it down. You choose its frame first.
- **Browse collection** — read, listen to or watch something from your media. It lifts the orbiter's comfort for the next couple of launches, and every point of comfort gives the bots you print extra battery.
- **Print or upgrade** — turn patterns your bots sent home into new media, or spend materials on upgrades that raise comfort for good.
- **Save & quit** — the orbiter also saves itself after every run.

### Bot frames

| Frame    | Special rule                       | Abilities              |
| -------- | ---------------------------------- | ---------------------- |
| Standard | None; the all-rounder              | Strike, Jammer, Repair |
| Scout    | Moving between zones costs half    | Strike, Jammer         |
| Hauler   | Sending loot home costs half       | Strike, Repair         |
| Medic    | Helping a survivor repairs the bot | Strike, Repair         |

Each frame's health, battery and abilities are set in `data/chassis.json`.

### On the surface

Each zone holds some mix of enemies, survivors, salvage and hazards. Every action costs battery:

- **Salvage** — pick up materials and patterns. They're on the bot, not yet safe.
- **Fight** — use one ability for one exchange; an enemy that survives strikes back.
- **Help a survivor** — they're added to the orbiter's contacts.
- **Transfer loot** — send everything carried up to the orbiter. Patterns are data and go by signal, which is cheap. Materials and media are physical and ride the launch pod, which costs more.
- **Move to a new zone** — leave this one behind for good.
- **[I] Check inventory** — see what the bot is carrying and what sending it home would cost. Free.
- **[S] Self destruct** — end the run on your own terms.

### Abilities

- **Manipulator Strike** — damages the enemy.
- **Signal Jammer** — the enemy can't strike back for two exchanges. Jamming again resets the count; it doesn't add to it.
- **Field Repair** — restores the bot's health, never past its starting maximum. The enemy still gets its swing.

### Hazards

- **Floodwater** — leaving the zone costs more battery.
- **Static Field** — drains battery after every action.
- **Spore Haze** — damages the bot after every action.

### How a run ends

A run ends when the bot's health or battery reaches zero, or when you self-destruct. Only what was transferred makes it home; anything still on the bot is lost with it. The deeper you go, the more likely a boss is waiting.

### Tips

- Transfer before risky fights. Loot on the bot isn't yours yet.
- A lone pattern is cheap to send, so beam patterns up as soon as you find them.
- Consume media before launching. The extra battery adds up.
- Pick a frame for the run you want: a Scout for covering ground, a Hauler for salvaging, a Medic for helping people.
