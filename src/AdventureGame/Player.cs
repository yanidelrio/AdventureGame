using System;
using System.Collections.Generic;
using static AdventureGame.Room;

namespace AdventureGame;

public class Player
{
    private readonly List<Item> _inventory = new List<Item>();

    public Room         CurrentRoom     { get; private set; }
    public string?      ReturnDirection { get; private set; }
    public PlayerHealth Health          { get; private set; } = PlayerHealth.Healthy;
    public bool         IsDefeated      => Health == PlayerHealth.Defeated;

    public IReadOnlyList<Item> Inventory => _inventory.AsReadOnly();

    public Player(Room startingRoom)
    {
        CurrentRoom = startingRoom ?? throw new ArgumentNullException(nameof(startingRoom));
    }

    // ── Movement ──────────────────────────────────────────────────────────────
    public bool TryMove(string direction, out string message)
        => TryMove(direction, out message, out _);

    public bool TryMove(string direction, out string message, out bool fatalEncounter)
    {
        fatalEncounter = false;

        if (direction != NORTH && direction != SOUTH && direction != EAST && direction != WEST)
        {
            message = $"Unknown direction {direction}. Choose {NORTH}, {SOUTH}, {EAST}, or {WEST}.";
            return false;
        }

        Room? destination = CurrentRoom.GetNeighbor(direction);
        if (destination is null)
        {
            message = $"There is no exit {direction} from {CurrentRoom.Name}.";
            return false;
        }

        Door? door = CurrentRoom.GetDoor(direction);
        if (door is not null && !door.IsOpen)
        {
            message = $"The {door.Name} is closed. You cannot pass.";
            return false;
        }

        Goblin? guard = CurrentRoom.FindGuard(direction);
        if (guard is not null && guard.TryBlockPassage(this, direction, out message, out fatalEncounter))
            return false;

        ReturnDirection = direction switch
        {
            NORTH => SOUTH,
            SOUTH => NORTH,
            EAST  => WEST,
            WEST  => EAST,
            _ => throw new InvalidOperationException("Unsupported movement direction.")
        };

        CurrentRoom = destination;
        message = $"You move {direction} to {CurrentRoom.Name}.";
        return true;
    }

    // ── Inventory ─────────────────────────────────────────────────────────────
    public bool TryTake(string itemName, out string message)
    {
        Item? item = CurrentRoom.FindItem(itemName);
        if (item is null)
        {
            message = $"There is no {itemName} in {CurrentRoom.Name}.";
            return false;
        }

        CurrentRoom.RemoveItem(item);
        _inventory.Add(item);
        message = $"You take the {item.Name}.";
        return true;
    }

    public bool TryDrop(string itemName, out string message)
    {
        int idx = _inventory.FindIndex(i =>
            string.Equals(i.Name, itemName, StringComparison.OrdinalIgnoreCase));

        if (idx < 0)
        {
            message = $"You are not carrying {itemName}.";
            return false;
        }

        Item item = _inventory[idx];
        CurrentRoom.PlaceItem(item);
        _inventory.RemoveAt(idx);
        message = $"You drop the {item.Name}.";
        return true;
    }

    public Item? FindItem(string itemName)
        => _inventory.Find(i => string.Equals(i.Name, itemName, StringComparison.OrdinalIgnoreCase));

    public bool Carries(Item item)
    {
        foreach (Item c in _inventory)
            if (ReferenceEquals(c, item)) return true;
        return false;
    }

    // ── Health ────────────────────────────────────────────────────────────────
    public PlayerHealth ReceiveGoblinAttack()
    {
        Health = Health == PlayerHealth.Healthy ? PlayerHealth.Wounded : PlayerHealth.Defeated;
        return Health;
    }

    public void Defeat() => Health = PlayerHealth.Defeated;

    public bool TryRecoverWithPotion(Potion potion, out string message)
    {
        ArgumentNullException.ThrowIfNull(potion);

        int idx = _inventory.FindIndex(i => ReferenceEquals(i, potion));
        if (idx < 0)
        {
            message = $"You must carry the {potion.Name} to use it.";
            return false;
        }

        if (Health != PlayerHealth.Wounded)
        {
            message = "You are already Healthy. The Potion is not needed.";
            return false;
        }

        _inventory.RemoveAt(idx);
        Health = PlayerHealth.Healthy;
        message = "You drink the Potion and recover. You are Healthy.";
        return true;
    }
}
