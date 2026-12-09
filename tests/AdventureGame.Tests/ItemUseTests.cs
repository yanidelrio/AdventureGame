using Xunit;

namespace AdventureGame.Tests;

public class ItemUseTests
{
    [Fact]
    public void VirtualUse_SelectsLampOverrideAndOrdinaryItemFallback()
    {
        Room   gallery = new Room("Gallery", "A lit gallery.");
        Lamp   lamp    = new Lamp("Lamp", "An oil lamp.");
        Item   coin    = new Item("Old Coin", "A worn coin.");
        gallery.PlaceItem(lamp);
        gallery.PlaceItem(coin);
        Player player  = new Player(gallery);
        Assert.True(player.TryTake("Lamp",     out _));
        Assert.True(player.TryTake("Old Coin", out _));

        Item selected = lamp;
        Assert.False(selected.TryUse(player, "Goblin", out _));   // lamp rejects target
        Assert.False(lamp.IsOn);
        Assert.True(selected.TryUse(player, null, out _));         // lamp on
        Assert.True(lamp.IsOn);
        Assert.True(selected.TryUse(player, null, out _));         // lamp off
        Assert.False(lamp.IsOn);

        selected = coin;
        Assert.False(selected.TryUse(player, null, out string msg));
        Assert.Contains("cannot use", msg);
    }

    [Fact]
    public void Potion_HealsWoundedAndIsConsumed()
    {
        Room   hall   = new Room("Hall", "A lit hall.");
        Potion potion = new Potion("Potion", "A healing vial.");
        hall.PlaceItem(potion);
        Player player = new Player(hall);
        Assert.True(player.TryTake("Potion", out _));

        // Not wounded — Potion not consumed
        Assert.False(potion.TryUse(player, null, out string msg1));
        Assert.Contains("already Healthy", msg1);
        Assert.Contains(potion, player.Inventory);

        // Wound the player via direct call
        player.ReceiveGoblinAttack();
        Assert.Equal(PlayerHealth.Wounded, player.Health);

        // Now potion heals
        Assert.True(potion.TryUse(player, null, out string msg2));
        Assert.Contains("recover", msg2);
        Assert.Equal(PlayerHealth.Healthy, player.Health);
        Assert.DoesNotContain(potion, player.Inventory);
    }

    [Fact]
    public void Weapon_DefeatsGoblinAndAllowsMovement()
    {
        Room workshop = new Room("Workshop", "A lit workshop.");
        Room hall     = new Room("Inner Hall", "A lit hall.");
        workshop.Connect(Room.EAST, hall);

        Goblin goblin = new Goblin("Goblin", Room.EAST);
        workshop.PlaceGoblin(goblin);

        Weapon weapon = new Weapon("Weapon", "A sharp sword.");
        workshop.PlaceItem(weapon);
        Player player = new Player(workshop);
        Assert.True(player.TryTake("Weapon", out _));

        // Confirm goblin blocks first
        Assert.False(player.TryMove(Room.EAST, out _));
        Assert.Equal(PlayerHealth.Wounded, player.Health);

        // Defeat goblin
        Assert.True(weapon.TryUse(player, "Goblin", out string msg));
        Assert.Contains("defeated", msg, System.StringComparison.OrdinalIgnoreCase);
        Assert.Empty(workshop.Goblins);

        // Movement now succeeds
        Assert.True(player.TryMove(Room.EAST, out _));
        Assert.Same(hall, player.CurrentRoom);
    }
}
