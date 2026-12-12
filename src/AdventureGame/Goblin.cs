using System;

namespace AdventureGame;

public class Goblin : Creature
{
    public string GuardedDirection { get; }

    public Goblin(string name, string guardedDirection) : base(name)
    {
        if (guardedDirection != Room.NORTH && guardedDirection != Room.SOUTH &&
            guardedDirection != Room.EAST  && guardedDirection != Room.WEST)
        {
            throw new ArgumentException("Use a cardinal direction.", nameof(guardedDirection));
        }

        GuardedDirection = guardedDirection;
    }

    public override string Appearance => $"{Name} (guarding the {GuardedDirection} exit)";

    public bool TryBlockPassage(Player player, string direction, out string message)
        => TryBlockPassage(player, direction, out message, out _);

    public bool TryBlockPassage(Player player, string direction, out string message,
        out bool fatalEncounter)
    {
        fatalEncounter = false;
        ArgumentNullException.ThrowIfNull(player);

        // Only block if this Goblin guards the attempted direction AND
        // is the registered guard for that exit in the player's current room.
        if (direction != GuardedDirection ||
            !ReferenceEquals(player.CurrentRoom.FindGuard(direction), this))
        {
            message = string.Empty;
            return false;
        }

        PlayerHealth outcome = player.ReceiveGoblinAttack();
        fatalEncounter = outcome == PlayerHealth.Defeated;

        message = fatalEncounter
            ? $"The {Name} attacks again. You have been defeated."
            : $"The {Name} blocks your path and strikes you. You are Wounded.";

        return true;
    }
}
