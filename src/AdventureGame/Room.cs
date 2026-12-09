using System;
using System.Collections.Generic;

namespace AdventureGame;

public class Room
{
    public const string NORTH = "NORTH";
    public const string SOUTH = "SOUTH";
    public const string EAST  = "EAST";
    public const string WEST  = "WEST";

    // ── Basic properties ──────────────────────────────────────────────────────
    public string Name        { get; }
    public string Description { get; set; }
    public bool   IsLit       { get; }

    // ── Exits ─────────────────────────────────────────────────────────────────
    public Room? North { get; private set; }
    public Room? South { get; private set; }
    public Room? East  { get; private set; }
    public Room? West  { get; private set; }

    // ── Items ─────────────────────────────────────────────────────────────────
    private readonly List<Item> _items = new List<Item>();
    public IReadOnlyList<Item> Items => _items.AsReadOnly();

    // ── Doors ─────────────────────────────────────────────────────────────────
    private readonly Dictionary<string, Door> _doors = new Dictionary<string, Door>();

    // ── Interactables (Lever, etc.) ───────────────────────────────────────────
    private readonly List<IInteractable> _interactables = new List<IInteractable>();
    public IReadOnlyList<IInteractable> Interactables => _interactables.AsReadOnly();

    // ── Goblins ───────────────────────────────────────────────────────────────
    private readonly List<Goblin> _goblins = new List<Goblin>();
    public IReadOnlyList<Goblin> Goblins => _goblins.AsReadOnly();

    // ── Treasure Chest ────────────────────────────────────────────────────────
    public TreasureChest? Chest { get; private set; }

    // ── Constructors ──────────────────────────────────────────────────────────
    public Room(string name, string description) : this(name, description, true) { }

    public Room(string name, string description, bool isLit)
    {
        Name        = name;
        Description = description;
        IsLit       = isLit;
    }

    // ── Exit helpers ──────────────────────────────────────────────────────────
    public Room? GetNeighbor(string direction)
    {
        return direction switch
        {
            NORTH => North,
            SOUTH => South,
            EAST  => East,
            WEST  => West,
            _     => null
        };
    }

    public static string GetReciprocalDirection(string direction)
    {
        return direction switch
        {
            NORTH => SOUTH,
            SOUTH => NORTH,
            EAST  => WEST,
            WEST  => EAST,
            _ => throw new ArgumentException($"Use {NORTH}, {SOUTH}, {EAST}, or {WEST}.", nameof(direction))
        };
    }

    public void Connect(string direction, Room room)
    {
        ArgumentNullException.ThrowIfNull(room, nameof(room));

        if (ReferenceEquals(this, room))
            throw new InvalidOperationException("A room cannot be its own neighbor.");

        string reciprocal = GetReciprocalDirection(direction);

        if (GetNeighbor(direction) is not null || room.GetNeighbor(reciprocal) is not null)
            throw new InvalidOperationException("One or both rooms have a preexisting connection.");

        SetNeighbor(direction, room);
        room.SetNeighbor(reciprocal, this);
    }

    private void SetNeighbor(string direction, Room neighbor)
    {
        switch (direction)
        {
            case NORTH: North = neighbor; break;
            case SOUTH: South = neighbor; break;
            case EAST:  East  = neighbor; break;
            case WEST:  West  = neighbor; break;
            default: throw new ArgumentException($"Use {NORTH}, {SOUTH}, {EAST}, or {WEST}.", nameof(direction));
        }
    }

    // ── Item helpers ──────────────────────────────────────────────────────────
    public void PlaceItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (_items.Exists(c => ReferenceEquals(c, item)))
            throw new InvalidOperationException("This room already contains the item.");

        _items.Add(item);
    }

    public void RemoveItem(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        int idx = _items.FindIndex(c => ReferenceEquals(c, item));
        if (idx < 0)
            throw new InvalidOperationException("This room does not contain the item.");

        _items.RemoveAt(idx);
    }

    public Item? FindItem(string itemName)
    {
        return _items.Find(i => string.Equals(i.Name, itemName, StringComparison.OrdinalIgnoreCase));
    }

    // ── Door helpers ──────────────────────────────────────────────────────────
    public Door? GetDoor(string direction)
    {
        return _doors.TryGetValue(direction, out Door? d) ? d : null;
    }

    public Door? FindDoor(string doorName)
    {
        foreach (Door d in _doors.Values)
            if (string.Equals(d.Name, doorName, StringComparison.OrdinalIgnoreCase))
                return d;
        return null;
    }

    public void AttachDoor(string direction, Door door)
    {
        ArgumentNullException.ThrowIfNull(door);

        string opposite = direction switch
        {
            NORTH => SOUTH,
            SOUTH => NORTH,
            EAST  => WEST,
            WEST  => EAST,
            _ => throw new ArgumentException("Use a cardinal direction.", nameof(direction))
        };

        Room? neighbor = GetNeighbor(direction);
        if (neighbor is null || !ReferenceEquals(neighbor.GetNeighbor(opposite), this))
            throw new InvalidOperationException("Attach a door to an existing reciprocal passage.");

        if (GetDoor(direction) is not null || neighbor.GetDoor(opposite) is not null)
            throw new InvalidOperationException("This passage already has a door.");

        _doors.Add(direction, door);
        neighbor._doors.Add(opposite, door);
    }

    // ── IOpenable lookup (Door or TreasureChest) ──────────────────────────────
    public IOpenable? FindOpenable(string name)
    {
        Door? door = FindDoor(name);
        if (door is not null) return door;

        if (Chest is not null && string.Equals(Chest.Name, name, StringComparison.OrdinalIgnoreCase))
            return Chest;

        return null;
    }

    // ── Interactable helpers ──────────────────────────────────────────────────
    public void PlaceInteractable(IInteractable interactable)
    {
        ArgumentNullException.ThrowIfNull(interactable);

        if (string.IsNullOrWhiteSpace(interactable.Name))
            throw new ArgumentException("An interactive object must have a name.", nameof(interactable));

        if (FindInteractable(interactable.Name) is not null)
            throw new InvalidOperationException("This room already contains an interactive object with that name.");

        _interactables.Add(interactable);
    }

    public IInteractable? FindInteractable(string name)
    {
        foreach (IInteractable i in _interactables)
            if (string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase))
                return i;
        return null;
    }

    // ── Goblin helpers ────────────────────────────────────────────────────────
    public void PlaceGoblin(Goblin goblin)
    {
        ArgumentNullException.ThrowIfNull(goblin);

        if (string.IsNullOrWhiteSpace(goblin.Name))
            throw new ArgumentException("A Goblin must have a name.", nameof(goblin));

        if (FindGoblin(goblin.Name) is not null)
            throw new InvalidOperationException("A Goblin with that name already exists in this room.");

        if (GetNeighbor(goblin.GuardedDirection) is null)
            throw new InvalidOperationException("A Goblin must guard an existing exit.");

        foreach (Goblin existing in _goblins)
        {
            if (ReferenceEquals(existing, goblin) || existing.GuardedDirection == goblin.GuardedDirection)
                throw new InvalidOperationException("This exit already has a Goblin guard.");
        }

        _goblins.Add(goblin);
    }

    public Goblin? FindGoblin(string name)
    {
        foreach (Goblin g in _goblins)
            if (string.Equals(g.Name, name, StringComparison.OrdinalIgnoreCase))
                return g;
        return null;
    }

    public Goblin? FindGuard(string direction)
    {
        foreach (Goblin g in _goblins)
            if (g.GuardedDirection == direction)
                return g;
        return null;
    }

    public bool RemoveGoblin(Goblin goblin) => _goblins.Remove(goblin);

    // ── Chest helper ──────────────────────────────────────────────────────────
    public void PlaceChest(TreasureChest chest)
    {
        ArgumentNullException.ThrowIfNull(chest);

        if (Chest is not null)
            throw new InvalidOperationException("This room already contains a Chest.");

        Chest = chest;
    }
}
