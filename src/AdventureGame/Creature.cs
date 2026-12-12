using System;

namespace AdventureGame;

// Abstract base for every creature type (GDD 4.5: "Different creature types may react
// differently to the player"). It cannot be instantiated; each concrete creature must
// supply its own Appearance.
public abstract class Creature
{
    public string Name { get; }

    protected Creature(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A creature must have a name.", nameof(name));

        Name = name;
    }

    // How this creature is described in a visible room.
    public abstract string Appearance { get; }
}
