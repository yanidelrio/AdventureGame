using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class TreasureChestTests
{
    [Fact]
    public void Chest_BeginsLockedWithContainedTreasureAndRejectsLookalikeKey()
    {
        Room  hall      = new Room("Inner Hall", "A lit hall.");
        Item  key       = new Item("Chest Key", "The correct key.");
        Item  lookalike = new Item("Chest Key", "A different key.");
        Item  treasure  = new Item("Treasure", "The objective.");
        TreasureChest chest = new TreasureChest("Treasure Chest", key, treasure);
        hall.PlaceChest(chest);
        Player player = new Player(hall);

        // No key at all
        Assert.False(chest.TryOpen(player, out _));
        Assert.True(chest.IsLocked);
        Assert.False(chest.IsOpen);
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.Empty(hall.Items);

        // Wrong key (lookalike)
        hall.PlaceItem(lookalike);
        Assert.True(player.TryTake("Chest Key", out _));
        Assert.False(chest.TryOpen(player, out _));
        Assert.True(chest.IsLocked);
        Assert.Same(treasure, chest.ContainedTreasure);
    }

    [Fact]
    public void Chest_OpensWithCompatibleKeyAndReleasesTreasureOnce()
    {
        Room  hall     = new Room("Inner Hall", "A lit hall.");
        Item  key      = new Item("Chest Key", "The key.");
        Item  treasure = new Item("Treasure", "The relic.");
        TreasureChest chest = new TreasureChest("Treasure Chest", key, treasure);
        hall.PlaceItem(key);
        hall.PlaceChest(chest);
        Player player = new Player(hall);

        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(chest.TryOpen(player, out string msg));
        Assert.Contains("Treasure is now in Inner Hall", msg);
        Assert.False(chest.IsLocked);
        Assert.True(chest.IsOpen);
        Assert.Null(chest.ContainedTreasure);
        Assert.Same(treasure, hall.FindItem("Treasure"));
        Assert.Contains(key, player.Inventory);  // key not consumed

        // Repeat — already open
        Assert.False(chest.TryOpen(player, out string again));
        Assert.Contains("already open", again);
    }

    [Fact]
    public void VictoryPath_TakingTreasureEndsGame()
    {
        string output = PlayWinningPath();
        Assert.Contains("You recovered the Treasure. Victory!", output);
        Assert.DoesNotContain("A Grue devours you.", output);
    }

    [Fact]
    public void OpenChestWithoutTaking_DoesNotWin()
    {
        // Open the chest but then QUIT without taking Treasure
        string output = PlayToOpenChest_ThenQuit();
        Assert.Contains("You leave the dungeon.", output);
        Assert.DoesNotContain("Victory!", output);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static string Play(params string[] commands)
    {
        TextReader orig_in  = Console.In;
        TextWriter orig_out = Console.Out;
        using StringReader input  = new StringReader(string.Join(Environment.NewLine, commands));
        using StringWriter output = new StringWriter();
        try
        {
            Console.SetIn(input);
            Console.SetOut(output);
            Program.Main();
        }
        finally
        {
            Console.SetIn(orig_in);
            Console.SetOut(orig_out);
        }
        return output.ToString();
    }

    private static string PlayWinningPath() => Play(
        "GO EAST", "TAKE LAMP", "USE LAMP",
        "GO NORTH", "TAKE IRON KEY",
        "GO SOUTH", "OPEN IRON DOOR", "GO EAST",
        "TAKE WEAPON", "INTERACT LEVER",
        "GO NORTH",                       // workshop
        "GO EAST",                        // first attempt — wounded
        "TAKE POTION", "USE POTION",      // heal
        "USE WEAPON ON GOBLIN",           // defeat goblin
        "GO EAST",                        // inner hall
        "TAKE CHEST KEY",
        "OPEN TREASURE CHEST",
        "TAKE TREASURE"
    );

    private static string PlayToOpenChest_ThenQuit() => Play(
        "GO EAST", "TAKE LAMP", "USE LAMP",
        "GO NORTH", "TAKE IRON KEY",
        "GO SOUTH", "OPEN IRON DOOR", "GO EAST",
        "TAKE WEAPON", "INTERACT LEVER",
        "GO NORTH",
        "GO EAST",                        // wounded
        "TAKE POTION", "USE POTION",
        "USE WEAPON ON GOBLIN",
        "GO EAST",
        "TAKE CHEST KEY",
        "OPEN TREASURE CHEST",
        "QUIT"                            // quit before taking treasure
    );
}
