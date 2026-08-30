using System;

public class CPHInline
{
    private Random random = new Random();

    public bool Execute()
    {
        // -------------------------------------------------
        // 1. Find out who used the Twitch command
        // -------------------------------------------------

        string user = null;

        // "%user%" is normally the viewer's display name.
        if (!CPH.TryGetArg("user", out user) || string.IsNullOrWhiteSpace(user))
        {
            // Fall back to userName if necessary.
            CPH.TryGetArg("userName", out user);
        }

        if (string.IsNullOrWhiteSpace(user))
        {
            user = "Adventurer";
        }


        // -------------------------------------------------
        // 2. Randomly choose a race and class
        // -------------------------------------------------

        string[] races =
        {
            "Human",
            "Elf",
            "Dwarf",
            "Halfling",
            "Dragonborn",
            "Gnome",
            "Half-Elf",
            "Half-Orc",
            "Tiefling"
        };

        string[] classes =
        {
            "Barbarian",
            "Bard",
            "Cleric",
            "Druid",
            "Fighter",
            "Monk",
            "Paladin",
            "Ranger",
            "Rogue",
            "Sorcerer",
            "Warlock",
            "Wizard"
        };

        string race = races[random.Next(races.Length)];
        string characterClass = classes[random.Next(classes.Length)];


        // -------------------------------------------------
        // 3. Roll the six ability scores
        //    using 4d6, drop the lowest
        // -------------------------------------------------

        int strength = RollStat();
        int dexterity = RollStat();
        int constitution = RollStat();
        int intelligence = RollStat();
        int wisdom = RollStat();
        int charisma = RollStat();


        // -------------------------------------------------
        // 4. Format everything into a Twitch message
        // -------------------------------------------------

        string message =
            $"{user} rolled a {race} {characterClass}! " +
            $"STR {strength} ({Modifier(strength)}), " +
            $"DEX {dexterity} ({Modifier(dexterity)}), " +
            $"CON {constitution} ({Modifier(constitution)}), " +
            $"INT {intelligence} ({Modifier(intelligence)}), " +
            $"WIS {wisdom} ({Modifier(wisdom)}), " +
            $"CHA {charisma} ({Modifier(charisma)})";


        // -------------------------------------------------
        // 5. Send the result back to Twitch chat
        // -------------------------------------------------

        CPH.SendMessage(message, true, true);

        return true;
    }


    // -----------------------------------------------------
    // Roll 4d6 and remove the lowest die.
    // -----------------------------------------------------

    private int RollStat()
    {
        int[] rolls = new int[4];

        for (int i = 0; i < 4; i++)
        {
            rolls[i] = random.Next(1, 7);
        }

        // Sort from smallest to largest.
        Array.Sort(rolls);

        // rolls[0] is now the lowest die.
        // Ignore it and add the other three.
        return rolls[1] + rolls[2] + rolls[3];
    }


    // -----------------------------------------------------
    // Calculate the D&D ability modifier.
    // Example:
    // 18 -> +4
    // 10 -> +0
    //  8 -> -1
    // -----------------------------------------------------

    private string Modifier(int score)
    {
        int modifier = (int)Math.Floor((score - 10) / 2.0);

        if (modifier >= 0)
        {
            return "+" + modifier;
        }

        return modifier.ToString();
    }
}
