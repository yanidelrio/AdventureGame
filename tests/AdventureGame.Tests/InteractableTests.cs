using Xunit;

namespace AdventureGame.Tests;

public class InteractableTests
{
    private sealed class TestMechanism : IInteractable
    {
        public string Name   => "Test Mechanism";
        public string Status => Used ? "used" : "unused";
        public bool   Used   { get; private set; }

        public bool TryInteract(out string message)
        {
            Used    = true;
            message = "Mechanism used.";
            return true;
        }
    }

    [Fact]
    public void Room_RegistersDifferentInteractiveTypesAndDispatchesByCapability()
    {
        Room storage     = new Room("Storage",  "A lit room.");
        Room destination = new Room("Workshop", "A lit workshop.");
        Lever lever      = new Lever("Lever", storage, destination, Room.NORTH);
        TestMechanism m  = new TestMechanism();

        storage.PlaceInteractable(lever);
        storage.PlaceInteractable(m);

        Assert.Equal(2, storage.Interactables.Count);
        Assert.Same(lever, storage.FindInteractable("LEVER"));
        Assert.Same(m,     storage.FindInteractable("test mechanism"));
        Assert.Null(destination.FindInteractable("Lever"));

        IInteractable selected = storage.FindInteractable("Lever")!;
        Assert.True(selected.TryInteract(out _));
        Assert.Equal("activated", selected.Status);
        Assert.Same(destination, storage.GetNeighbor(Room.NORTH));

        // Repeat has no effect
        Assert.False(selected.TryInteract(out _));

        Assert.True(storage.FindInteractable("Test Mechanism")!.TryInteract(out _));
        Assert.True(m.Used);
    }
}
