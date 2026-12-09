using System;

namespace AdventureGame;

public class UseCommand : ICommand
{
    public string Verb => ICommand.USE;

    // Parses "LAMP ON GOBLIN" -> itemName="LAMP", targetName="GOBLIN"
    // Parses "LAMP"           -> itemName="LAMP", targetName=null
    // Returns false for missing names or repeated ON separators.
    public static bool TryParseArguments(string arguments, out string itemName, out string? targetName)
    {
        string[] words = arguments.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int separator = Array.FindIndex(words, w => w.Equals("ON", StringComparison.OrdinalIgnoreCase));

        itemName   = string.Empty;
        targetName = null;

        if (words.Length == 0) return false;

        if (separator == -1)
        {
            itemName = string.Join(" ", words);
            return true;
        }

        // ON at start, at end, or repeated
        if (separator == 0 || separator == words.Length - 1 ||
            Array.FindIndex(words, separator + 1,
                w => w.Equals("ON", StringComparison.OrdinalIgnoreCase)) >= 0)
        {
            return false;
        }

        itemName   = string.Join(" ", words, 0, separator);
        targetName = string.Join(" ", words, separator + 1, words.Length - separator - 1);
        return true;
    }

    public bool HasValidArguments(string[] words, out string message)
    {
        string args  = string.Join(" ", words, 1, words.Length - 1);
        bool   valid = TryParseArguments(args, out _, out _);
        message = valid ? string.Empty : "Use USE <object> [ON <target>].";
        return valid;
    }

    public void Execute(Player player, string target)
    {
        if (!TryParseArguments(target, out string itemName, out string? targetName))
        {
            Console.WriteLine("Use USE <object> [ON <target>].");
            return;
        }

        Item? selectedItem = player.FindItem(itemName);
        if (selectedItem is null)
        {
            Console.WriteLine($"You are not carrying {itemName}.");
            return;
        }

        selectedItem.TryUse(player, targetName, out string message);
        Console.WriteLine(message);
    }

    public string DescribeInterruptedAttempt()
        => "A heavy movement in the darkness interrupts your thoughts.";
}
