using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[CollectionDefinition("Console I/O", DisableParallelization = true)]
public class ConsoleIoCollection { }

[Collection("Console I/O")]
public class GrueCommandTests
{
    private static string Play(params string[] commands)
    {
        TextReader originalInput  = Console.In;
        TextWriter originalOutput = Console.Out;
        using StringReader input  = new StringReader(string.Join(Environment.NewLine, commands));
        using StringWriter output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);
            Program.Main();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }

        return output.ToString();
    }

    [Fact]
    public void Grue_InterceptsUnsafeAttemptsButAllowsMalformedInputAndRetreat()
    {
        string fatalMove = Play("GO EAST", "GO NORTH", "GO UP", "QUIT");
        Assert.Contains("A Grue devours you. You have been defeated.", fatalMove);
        Assert.DoesNotContain("You leave the dungeon.", fatalMove);

        string safeRetreat = Play("GO EAST", "GO NORTH", "LOOK EXTRA", "GO SOUTH", "QUIT");
        Assert.Contains("LOOK takes no arguments.", safeRetreat);
        Assert.Contains("You move SOUTH to Gallery.", safeRetreat);
        Assert.DoesNotContain("A Grue devours you.", safeRetreat);
        Assert.Contains("You leave the dungeon.", safeRetreat);

        string fatalTake = Play("GO EAST", "GO NORTH", "TAKE BRASS TOKEN", "QUIT");
        Assert.Contains("A Grue devours you. You have been defeated.", fatalTake);
        Assert.DoesNotContain("You take the Brass Token.", fatalTake);
        Assert.DoesNotContain("You leave the dungeon.", fatalTake);
    }

    [Fact]
    public void WoodenDoor_IsClosedButUnlockedAndOpensWithoutKey()
    {
        string output = Play("GO EAST", "GO SOUTH", "OPEN WOODEN DOOR", "GO SOUTH",
                             "GO NORTH", "OPEN WOODEN DOOR", "QUIT");

        int blocked  = output.IndexOf("The Wooden Door is closed. You cannot pass.", StringComparison.Ordinal);
        int opened   = output.IndexOf("You open the Wooden Door.", StringComparison.Ordinal);
        int entered  = output.IndexOf("You move SOUTH to Chapel.", StringComparison.Ordinal);
        int returned = output.IndexOf("You move NORTH to Gallery.", StringComparison.Ordinal);
        int already  = output.IndexOf("The Wooden Door is already open.", StringComparison.Ordinal);

        Assert.True(blocked >= 0);
        Assert.True(opened > blocked);
        Assert.True(entered > opened);
        Assert.True(returned > entered);
        Assert.True(already > returned);
        Assert.DoesNotContain("You need its key", output);
        Assert.Contains("You leave the dungeon.", output);
    }

    [Fact]
    public void OtherAvailableExitInDarkness_IsFatalBeforeMovement()
    {
        string output = Play("GO EAST", "GO NORTH", "GO EAST", "QUIT");
        Assert.Contains("A Grue devours you. You have been defeated.", output);
        Assert.DoesNotContain("You move EAST to Crypt.", output);
        Assert.DoesNotContain("You leave the dungeon.", output);
    }

    [Theory]
    [InlineData("TAKE LANTERN", "You take the Lantern.")]
    [InlineData("USE LANTERN",  "You are not carrying LANTERN.")]
    public void SwitchedOffLampOnFloorInDarkness_IsFatal(string attempt, string normalOutcome)
    {
        string output = Play("GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "USE LAMP", attempt, "QUIT");
        int dark = output.IndexOf("The room falls dark.", StringComparison.Ordinal);
        int grue = output.IndexOf("A Grue devours you.", StringComparison.Ordinal);
        Assert.True(dark >= 0 && grue > dark);
        Assert.DoesNotContain(normalOutcome, output);
        Assert.DoesNotContain("You leave the dungeon.", output);
    }

    [Fact]
    public void UnknownVerbInDarkness_IsRejectedAndRetreatStillWorks()
    {
        string output = Play("GO EAST", "GO NORTH", "FLY NORTH", "GO SOUTH", "QUIT");
        Assert.Contains("Unknown command.", output);
        Assert.Contains("You move SOUTH to Gallery.", output);
        Assert.DoesNotContain("A Grue devours you.", output);
        Assert.Contains("You leave the dungeon.", output);
    }

    [Fact]
    public void InterruptedCommands_KeepTheirNarrationAndSkipNormalEffects()
    {
        string move = Play("GO EAST", "GO NORTH", "GO UP", "QUIT");
        Assert.Contains("You rush blindly ahead", move);
        Assert.DoesNotContain("You leave the dungeon.", move);

        string inventory = Play("GO EAST", "GO NORTH", "INVENTORY", "QUIT");
        Assert.Contains("You rummage through your belongings", inventory);
        Assert.DoesNotContain("Inventory:", inventory);
    }

    [Fact]
    public void Use_UncarriedTargetInDarknessIsFatalButMissingArgumentIsNot()
    {
        string absent = Play("GO EAST", "GO NORTH", "USE MICROPHONE", "QUIT");
        Assert.Contains("A Grue devours you.", absent);
        Assert.DoesNotContain("You leave the dungeon.", absent);

        string malformed = Play("GO EAST", "GO NORTH", "USE", "GO SOUTH", "QUIT");
        Assert.Contains("Use USE <object> [ON <target>].", malformed);
        Assert.Contains("You move SOUTH to Gallery.", malformed);
        Assert.DoesNotContain("A Grue devours you.", malformed);
        Assert.Contains("You leave the dungeon.", malformed);
    }
}
