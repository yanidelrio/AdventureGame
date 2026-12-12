using System;
using System.Collections.Generic;
using System.Linq;
using static AdventureGame.ICommand;
using static AdventureGame.Room;

namespace AdventureGame;

public class Program
{
    public const string QUIT = "QUIT";

    public static void Main()
    {
        // ── Build the dungeon ────────────────────────────────────────────────
        Room entrance  = new Room("Entrance",   "A dry stone chamber with daylight spilling through the doorway.");
        Room gallery   = new Room("Gallery",    "A long gallery lined with faded banners.");
        Room archive   = new Room("Archive",    "An archive whose shelves hold dust-covered chronicles.", false);
        Room storage   = new Room("Storage",    "A small storeroom with stacked wooden crates.");
        Room workshop  = new Room("Workshop",   "A quiet workshop lined with tools and benches.");
        Room innerHall = new Room("Inner Hall", "A quiet hall behind the workshop.");
        Room chapel    = new Room("Chapel",     "A small chapel with a cracked stained-glass window.");
        Room crypt     = new Room("Crypt",      "A narrow crypt with empty stone niches.");

        entrance.Connect(EAST,  gallery);
        gallery.Connect(NORTH,  archive);
        archive.Connect(EAST,   crypt);   // second exit from the dark room (GDD 9.2)
        gallery.Connect(EAST,   storage);
        gallery.Connect(SOUTH,  chapel);
        workshop.Connect(EAST,  innerHall);

        // ── Keys and Doors ───────────────────────────────────────────────────
        Item ironKey  = new Item("Iron Key",  "A cold iron key with a square bow.");
        Door ironDoor = new Door("Iron Door", ironKey);
        archive.PlaceItem(ironKey);
        gallery.AttachDoor(EAST, ironDoor);

        // Unlocked but closed door (GDD AGB-FR-014): opens without a key.
        Door woodenDoor = new Door("Wooden Door");
        gallery.AttachDoor(SOUTH, woodenDoor);

        // ── Items ────────────────────────────────────────────────────────────
        Item oldCoin    = new Item("Old Coin",    "A tarnished coin stamped with a forgotten crest.");
        Item copperRing = new Item("Copper Ring", "A small ring with a dull copper finish.");
        Item brassToken = new Item("Brass Token", "A square brass token etched with a small tower.");
        Lamp lamp       = new Lamp("Lamp",        "A sturdy oil lamp with a metal switch.");

        gallery.PlaceItem(oldCoin);
        gallery.PlaceItem(copperRing);
        gallery.PlaceItem(lamp);
        archive.PlaceItem(brassToken);

        // A switched-off lamp lying in the dark room (GDD 9.2: TAKE/USE in darkness).
        Lamp lantern = new Lamp("Lantern", "An old brass lantern, unlit.");
        archive.PlaceItem(lantern);

        Weapon weapon = new Weapon("Weapon", "A balanced sword suited to fighting a Goblin.");
        Potion potion = new Potion("Potion", "A small vial of restorative medicine.");
        storage.PlaceItem(weapon);
        workshop.PlaceItem(potion);

        // ── Lever ────────────────────────────────────────────────────────────
        Lever lever = new Lever("Lever", storage, workshop, NORTH);
        storage.PlaceInteractable(lever);

        // ── Goblin ───────────────────────────────────────────────────────────
        Goblin goblin = new Goblin("Goblin", EAST);
        workshop.PlaceGoblin(goblin);

        // ── Treasure Chest ───────────────────────────────────────────────────
        Item chestKey = new Item("Chest Key", "A small brass key with a carved handle.");
        Item treasure = new Item("Treasure",  "An ornate golden relic worth the journey.");
        TreasureChest chest = new TreasureChest("Treasure Chest", chestKey, treasure);

        innerHall.PlaceItem(chestKey);
        innerHall.PlaceChest(chest);

        // ── Commands ─────────────────────────────────────────────────────────
        Player player = new Player(entrance);

        IReadOnlyList<ICommand> commands = new ICommand[]
        {
            new GoCommand(),
            new LookCommand(),
            new TakeCommand(),
            new DropCommand(),
            new InventoryCommand(),
            new UseCommand(),
            new OpenCommand(),
            new InteractCommand()
        };

        // ── Startup display ──────────────────────────────────────────────────
        Console.WriteLine("Adventure Game — Treasure and Victory");
        Console.WriteLine(
            $"Commands: {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, " +
            $"{USE} <item name>, {OPEN} <object name>, {INTERACT} <object name>, {INVENTORY}, {QUIT}.");

        ShowRoom(player);

        // ── Main loop ────────────────────────────────────────────────────────
        while (true)
        {
            Console.Write("> ");
            string normalized = NormalizeInput(Console.ReadLine());

            if (normalized.Length == 0)
            {
                Console.WriteLine(
                    $"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, " +
                    $"{USE} <item name>, {OPEN} <object name>, {INTERACT} <object name>, {INVENTORY}, or {QUIT}.");
                continue;
            }

            string[] words  = normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            string   verb   = words[0];
            string   target = words.Length > 1 ? string.Join(" ", words, 1, words.Length - 1) : "";

            // ── QUIT (session control, always safe) ──────────────────────────
            if (verb == QUIT)
            {
                if (words.Length != 1) { Console.WriteLine($"{QUIT} takes no arguments."); continue; }
                Console.WriteLine("You leave the dungeon.");
                break;
            }

            // ── Recognize gameplay command ───────────────────────────────────
            ICommand? selected = FindCommand(verb, commands);

            if (selected is null)
            {
                Console.WriteLine(
                    $"Unknown command. Use {GO} <direction>, {LOOK}, {TAKE} <item name>, " +
                    $"{DROP} <item name>, {USE} <item name>, {OPEN} <object name>, " +
                    $"{INTERACT} <object name>, {INVENTORY}, or {QUIT}.");
                continue;
            }

            // ── Syntax check ─────────────────────────────────────────────────
            if (!selected.HasValidArguments(words, out string syntaxError))
            {
                Console.WriteLine(syntaxError);
                continue;
            }

            // ── Grue hazard ──────────────────────────────────────────────────
            bool interrupted = false;

            if (!HasLight(player))
            {
                bool safeRetreat = verb == GO && target == player.ReturnDirection;

                bool safeLampReactivation =
                    verb == USE &&
                    UseCommand.TryParseArguments(target, out string lampName, out string? lampTarget) &&
                    lampTarget is null &&
                    player.FindItem(lampName) is Lamp pLamp && !pLamp.IsOn;

                if (!safeRetreat && !safeLampReactivation)
                {
                    Console.WriteLine(selected.DescribeInterruptedAttempt());
                    Console.WriteLine("A Grue devours you. You have been defeated.");
                    player.Defeat();
                    interrupted = true;
                }
            }

            // ── Normal execution ─────────────────────────────────────────────
            if (!interrupted)
                selected.Execute(player, target);

            // ── Terminal checks ──────────────────────────────────────────────
            if (player.IsDefeated)
                break;

            if (player.Carries(treasure))
            {
                Console.WriteLine("You recovered the Treasure. Victory!");
                break;
            }
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    public static string NormalizeInput(string? input)
        => input?.Trim().ToUpperInvariant() ?? QUIT;

    private static ICommand? FindCommand(string verb, IReadOnlyList<ICommand> commands)
    {
        foreach (ICommand c in commands)
            if (c.Verb == verb) return c;
        return null;
    }

    public static bool HasLight(Player player)
    {
        Room room = player.CurrentRoom;
        return room.IsLit ||
               player.Inventory.OfType<Lamp>().Any(l => l.IsOn) ||
               room.Items.OfType<Lamp>().Any(l => l.IsOn);
    }

    public static void ShowRoom(Player player)
    {
        if (!HasLight(player))
        {
            Console.WriteLine("It is dark. You cannot see the room or its contents.");
            return;
        }

        Room room = player.CurrentRoom;
        Console.WriteLine($"{room.Name}: {room.Description}");
        Console.WriteLine($"  {NORTH}: {room.North?.Name ?? "(none)"}");
        Console.WriteLine($"  {SOUTH}: {room.South?.Name ?? "(none)"}");
        Console.WriteLine($"   {EAST}: {room.East?.Name  ?? "(none)"}");
        Console.WriteLine($"   {WEST}: {room.West?.Name  ?? "(none)"}");

        if (room.Items.Count == 0)
            Console.WriteLine("  Items: (none)");
        else
            Console.WriteLine($"  Items: {string.Join(", ", room.Items.Select(i => i.Name))}");

        // Doors
        foreach (string dir in new[] { NORTH, SOUTH, EAST, WEST })
        {
            Door? door = room.GetDoor(dir);
            if (door is not null)
            {
                string state = door.IsOpen ? "open" : door.IsLocked ? "locked" : "closed";
                Console.WriteLine($"  {dir} door: {door.Name} ({state})");
            }
        }

        // Interactables (Levers, etc.)
        foreach (IInteractable interactable in room.Interactables)
            Console.WriteLine($"  Mechanism: {interactable.Name} ({interactable.Status})");

        // Goblins
        foreach (Creature creature in room.Goblins)
            Console.WriteLine($"  Creature: {creature.Appearance}");

        // Treasure Chest
        if (room.Chest is TreasureChest tc)
        {
            string state = tc.IsOpen ? "open" : tc.IsLocked ? "locked" : "closed";
            Console.WriteLine($"  Container: {tc.Name} ({state})");
        }
    }

    public static void ShowInventory(Player player)
    {
        if (player.Inventory.Count == 0)
        {
            Console.WriteLine("Inventory: (empty)");
            return;
        }

        Console.WriteLine("Inventory:");
        foreach (Item item in player.Inventory)
            Console.WriteLine($"  - {item.Name}: {item.Description}");
    }
}
