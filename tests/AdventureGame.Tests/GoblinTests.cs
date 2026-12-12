using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class GoblinTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Defeat_TransitionsDirectlyToTerminalHealth(bool wounded)
    {
        Player player = new Player(new Room("Room", "A room."));
        if (wounded) player.ReceiveGoblinAttack();
        player.Defeat();
        Assert.Equal(PlayerHealth.Defeated, player.Health);
        Assert.True(player.IsDefeated);
    }

    [Fact]
    public void Goblin_IsACreatureAndSuppliesItsOwnAppearance()
    {
        Creature creature = new Goblin("Goblin", Room.EAST);

        Assert.True(typeof(Creature).IsAbstract);
        Assert.Equal("Goblin", creature.Name);
        Assert.Equal("Goblin (guarding the EAST exit)", creature.Appearance);
        Assert.Throws<ArgumentException>(() => new Goblin(" ", Room.EAST));
    }

    [Fact]
    public void GuardedMovement_WoundsThenDefeatsWithoutMoving()
    {
        Room storage  = new Room("Storage",  "A lit storeroom.");
        Room workshop = new Room("Workshop", "A lit workshop.");
        Room hall     = new Room("Inner Hall", "A lit hall.");
        storage.Connect(Room.NORTH, workshop);
        workshop.Connect(Room.EAST, hall);

        Goblin goblin = new Goblin("Goblin", Room.EAST);
        workshop.PlaceGoblin(goblin);
        Player player = new Player(storage);

        Assert.True(player.TryMove(Room.NORTH, out _));
        Assert.Equal(PlayerHealth.Healthy, player.Health);

        // First attempt — becomes Wounded, stays in Workshop
        Assert.False(player.TryMove(Room.EAST, out string msg1));
        Assert.Contains("Wounded", msg1);
        Assert.Same(workshop, player.CurrentRoom);
        Assert.Equal(PlayerHealth.Wounded, player.Health);
        Assert.False(player.IsDefeated);

        // Second attempt — becomes Defeated, stays in Workshop
        Assert.False(player.TryMove(Room.EAST, out string msg2));
        Assert.Contains("defeated", msg2, StringComparison.OrdinalIgnoreCase);
        Assert.Same(workshop, player.CurrentRoom);
        Assert.True(player.IsDefeated);
    }

    [Fact]
    public void GoblinDoesNotBlockOtherExits()
    {
        Room storage  = new Room("Storage",  "A lit storeroom.");
        Room workshop = new Room("Workshop", "A lit workshop.");
        Room hall     = new Room("Inner Hall", "A lit hall.");
        storage.Connect(Room.NORTH, workshop);  // workshop SOUTH -> storage
        workshop.Connect(Room.EAST, hall);

        Goblin goblin = new Goblin("Goblin", Room.EAST);
        workshop.PlaceGoblin(goblin);
        Player player = new Player(workshop);

        // SOUTH is not guarded — player moves freely to Storage
        bool moved = player.TryMove(Room.SOUTH, out _);
        Assert.True(moved);
        Assert.Same(storage, player.CurrentRoom);
        Assert.Equal(PlayerHealth.Healthy, player.Health);
    }
}
