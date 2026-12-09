using static AdventureGame.Room;
using Xunit;

namespace AdventureGame.Tests;

public class TakeTests
{
    private static (Room Gallery, Room Archive, Player Player, Item Coin, Item Ring, Item Token) CreateScenario()
    {
        var (entrance, gallery, archive) = RoomTests.CreateDungeon();
        Item coin  = new Item("Old Coin",    "A tarnished coin.");
        Item ring  = new Item("Copper Ring", "A copper ring.");
        Item token = new Item("Brass Token", "A brass token.");
        gallery.PlaceItem(coin);
        gallery.PlaceItem(ring);
        archive.PlaceItem(token);
        return (gallery, archive, new Player(entrance), coin, ring, token);
    }

    [Fact]
    public void TryTake_CarriesOriginalItemsFromDifferentRooms()
    {
        var (gallery, archive, player, coin, ring, token) = CreateScenario();

        Assert.True(player.TryMove(EAST,  out _));
        Assert.True(player.TryTake("old coin", out _));
        Assert.True(player.TryMove(NORTH, out _));
        Assert.True(player.TryTake("BRASS TOKEN", out _));

        Assert.Single(gallery.Items);
        Assert.Same(ring,  gallery.Items[0]);
        Assert.Empty(archive.Items);
        Assert.Equal(2, player.Inventory.Count);
        Assert.Same(coin,  player.Inventory[0]);
        Assert.Same(token, player.Inventory[1]);
    }

    [Fact]
    public void TryDrop_DropAndRetakePreservesIdentity()
    {
        var (gallery, archive, player, coin, _, _) = CreateScenario();

        Assert.True(player.TryMove(EAST, out _));
        Assert.True(player.TryTake("old coin", out _));
        Assert.True(player.TryMove(NORTH, out _));
        Assert.True(player.TryDrop("old coin", out _));
        Assert.Same(coin, archive.FindItem("Old Coin"));
        Assert.True(player.TryTake("old coin", out _));
        Assert.Same(coin, player.Inventory[0]);
    }
}
