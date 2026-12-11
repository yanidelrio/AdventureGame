# Adventure Game

Text-based dungeon game in C# (.NET) for COMP2400. Implements the Game Design Document (GDD v1.7.0).

## Requirements

- .NET SDK 10.0 (the projects target `net10.0`)

## Build, test, run

From the repository root:

```cmd
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

## Commands

`GO <direction>`, `LOOK`, `TAKE <item>`, `DROP <item>`, `USE <item> [ON <target>]`,
`OPEN <object>`, `INTERACT <object>`, `INVENTORY`, `QUIT`.
Directions: `NORTH`, `SOUTH`, `EAST`, `WEST`. Input is case-insensitive.

## Map

```text
Entrance --EAST--> Gallery --NORTH--> Archive (dark, unlit Lantern) --EAST--> Crypt
                      |  \
                      |   SOUTH (Wooden Door, unlocked) --> Chapel
                      |
                    EAST (Iron Door, key in Archive)
                      |
                   Storage --NORTH (Lever)--> Workshop --EAST (Goblin)--> Inner Hall
```

## Winning path

```text
GO EAST, TAKE LAMP, USE LAMP, GO NORTH, TAKE IRON KEY, GO SOUTH,
OPEN IRON DOOR, GO EAST, TAKE WEAPON, INTERACT LEVER, GO NORTH,
GO EAST (wounded), TAKE POTION, USE POTION, USE WEAPON ON GOBLIN,
GO EAST, TAKE CHEST KEY, OPEN TREASURE CHEST, TAKE TREASURE
```

## Project layout

```text
src/AdventureGame/        game source
tests/AdventureGame.Tests xUnit tests
TRACEABILITY.md           GDD requirement to code/test mapping
```
