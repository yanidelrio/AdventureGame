using static AdventureGame.Room;
using Xunit;

namespace AdventureGame.Tests;

public class RoomConnectionTests
{
    [Fact]
    public void Connect_RejectsOccupiedForwardExitWithoutChangingLinks()
    {
        var (entrance, gallery, _) = RoomTests.CreateDungeon();
        Room workshop = new Room("Workshop", "A workroom.");

        Assert.Throws<InvalidOperationException>(() => entrance.Connect(EAST, workshop));
        Assert.Same(gallery,  entrance.East);
        Assert.Same(entrance, gallery.West);
        Assert.Null(workshop.West);
    }

    [Fact]
    public void Connect_RejectsSelfConnection()
    {
        Room room = new Room("Isolated", "No exits.");
        Assert.Throws<InvalidOperationException>(() => room.Connect(NORTH, room));
        Assert.Null(room.North);
        Assert.Null(room.South);
    }

    [Fact]
    public void Connect_RejectsUnknownDirection()
    {
        Room first  = new Room("First",  "First room.");
        Room second = new Room("Second", "Second room.");
        Assert.Throws<ArgumentException>(() => first.Connect("UP", second));
    }
}
