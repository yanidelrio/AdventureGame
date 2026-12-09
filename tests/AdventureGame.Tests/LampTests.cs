using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class LampTests
{
    [Fact]
    public void Lamp_InheritsItemAndPreservesItsIdentityAndState()
    {
        Room   gallery = new Room("Gallery", "A lit gallery.");
        Lamp   lamp    = new Lamp("Lamp", "A sturdy oil lamp.");
        gallery.PlaceItem(lamp);
        Player player  = new Player(gallery);
        UseCommand use = new UseCommand();

        Assert.IsAssignableFrom<Item>(lamp);
        Assert.Equal("Lamp", lamp.Name);
        Assert.False(lamp.IsOn);
        Assert.Null(player.FindItem("LAMP"));

        use.Execute(player, "LAMP");        // uncarried — no effect
        Assert.False(lamp.IsOn);
        Assert.True(player.TryTake("Lamp", out _));
        Assert.Same(lamp, player.FindItem("lAmP"));
        use.Execute(player, "lamp");        // carried — toggles on
        Assert.True(lamp.IsOn);

        Assert.True(player.TryDrop("Lamp", out _));
        Assert.Same(lamp, Assert.Single(gallery.Items));
        Assert.Null(player.FindItem("lamp"));
        use.Execute(player, "LAMP");        // uncarried again — no effect
        Assert.True(lamp.IsOn);             // still on
    }

    [Fact]
    public void ActiveLamp_IlluminatesArchiveAfterDropAndCanBeRecovered()
    {
        Room gallery = new Room("Gallery",  "A lit gallery.");
        Room archive = new Room("Archive",  "A dark archive.", false);
        gallery.Connect(Room.NORTH, archive);
        archive.PlaceItem(new Item("Brass Token", "A heavy brass token."));
        Lamp lamp = new Lamp("Lamp", "A sturdy oil lamp.");
        gallery.PlaceItem(lamp);
        Player player = new Player(gallery);

        Assert.True(player.TryTake("Lamp", out _));
        new UseCommand().Execute(player, "Lamp");
        Assert.True(player.TryMove(Room.NORTH, out _));
        Assert.True(Program.HasLight(player));

        Assert.True(player.TryDrop("Lamp", out _));
        Assert.Contains(lamp, archive.Items);
        Assert.True(lamp.IsOn);
        Assert.True(Program.HasLight(player));

        Assert.True(player.TryTake("Lamp", out _));
        Assert.Same(lamp, player.FindItem("LAMP"));
        Assert.True(Program.HasLight(player));
    }

    [Fact]
    public void UseCommand_ImplementsTheInheritedInterface()
    {
        Room   gallery = new Room("Gallery", "A lit gallery.");
        Lamp   lamp    = new Lamp("Lamp", "A sturdy oil lamp.");
        gallery.PlaceItem(lamp);
        Player player  = new Player(gallery);
        Assert.True(player.TryTake("Lamp", out _));

        ICommand command = new UseCommand();
        Assert.Equal(ICommand.USE, command.Verb);
        Assert.False(command.HasValidArguments(new[] { ICommand.USE }, out _));
        Assert.True(command.HasValidArguments(new[] { ICommand.USE, "LAMP" }, out _));
        command.Execute(player, "LAMP");
        Assert.True(lamp.IsOn);
    }
}
