using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class DoorTests
{
    [Fact]
    public void TryOpen_RequiresExactCarriedKeyAndDoesNotConsumeIt()
    {
        Room  gallery   = new Room("Gallery", "A lit gallery.");
        Item  key       = new Item("Iron Key", "The compatible key.");
        Item  lookalike = new Item("Iron Key", "A different key.");
        Door  door      = new Door("Iron Door", key);
        Player player   = new Player(gallery);

        Assert.True(door.IsLocked);
        Assert.False(door.IsOpen);
        Assert.False(door.TryOpen(player, out _));

        gallery.PlaceItem(lookalike);
        Assert.True(player.TryTake("Iron Key", out _));
        Assert.False(door.TryOpen(player, out _));
        Assert.True(door.IsLocked);

        gallery.PlaceItem(key);
        Assert.True(player.TryTake("Iron Key", out _));
        Assert.True(door.TryOpen(player, out string msg));
        Assert.Equal("You unlock and open the Iron Door.", msg);
        Assert.False(door.IsLocked);
        Assert.True(door.IsOpen);
        Assert.Contains(key, player.Inventory);
        Assert.False(door.TryOpen(player, out string again));
        Assert.Equal("The Iron Door is already open.", again);
    }

    [Fact]
    public void UnlockedDoor_OpensWithoutAKey()
    {
        Door   door   = new Door("Wooden Door");
        Player player = new Player(new Room("Hall", "A lit hall."));

        Assert.False(door.IsLocked);
        Assert.False(door.IsOpen);
        Assert.True(door.TryOpen(player, out string msg));
        Assert.Equal("You open the Wooden Door.", msg);
        Assert.True(door.IsOpen);
    }

    [Fact]
    public void AttachDoor_UsesOneReferenceAndRejectsConflicts()
    {
        Room  gallery = new Room("Gallery", "A lit gallery.");
        Room  storage = new Room("Storage", "A lit storeroom.");
        gallery.Connect(Room.EAST, storage);
        Door door = new Door("Iron Door");

        gallery.AttachDoor(Room.EAST, door);
        Assert.Same(door, gallery.GetDoor(Room.EAST));
        Assert.Same(door, storage.GetDoor(Room.WEST));

        Assert.Throws<InvalidOperationException>(() => gallery.AttachDoor(Room.EAST, new Door("Other")));
        Assert.Same(door, gallery.GetDoor(Room.EAST));
    }

    [Fact]
    public void TryMove_RejectsClosedDoorWithoutChangingReturnDirection()
    {
        Room entrance = new Room("Entrance", "Lit entrance.");
        Room gallery  = new Room("Gallery",  "Lit gallery.");
        Room storage  = new Room("Storage",  "Lit storage.");
        entrance.Connect(Room.EAST, gallery);
        gallery.Connect(Room.EAST, storage);
        Item key  = new Item("Iron Key", "The key.");
        Door door = new Door("Iron Door", key);
        gallery.AttachDoor(Room.EAST, door);
        gallery.PlaceItem(key);
        Player player = new Player(entrance);

        Assert.True(player.TryMove(Room.EAST, out _));
        Assert.Equal(Room.WEST, player.ReturnDirection);
        Assert.False(player.TryMove(Room.EAST, out string blocked));
        Assert.Equal("The Iron Door is closed. You cannot pass.", blocked);
        Assert.Same(gallery, player.CurrentRoom);
        Assert.Equal(Room.WEST, player.ReturnDirection);

        Assert.True(player.TryTake("Iron Key", out _));
        Assert.True(door.TryOpen(player, out _));
        Assert.True(player.TryMove(Room.EAST, out _));
        Assert.Same(storage, player.CurrentRoom);
    }

    [Fact]
    public void OpenCommand_UsesInheritedInterfaceAndArgumentRules()
    {
        ICommand command = new OpenCommand();
        Assert.Equal(ICommand.OPEN, command.Verb);
        Assert.False(command.HasValidArguments(new[] { ICommand.OPEN }, out _));
        Assert.True(command.HasValidArguments(new[] { ICommand.OPEN, "IRON", "DOOR" }, out _));
    }
}
