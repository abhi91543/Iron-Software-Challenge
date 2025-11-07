using System;
using System.Text;
using System.Collections.Generic;

public class OldPhonePadSolution
{
    // The key mapping for the phone pad
    private static readonly Dictionary<char, string> KeyMap = new Dictionary<char, string>
    {
        {'1', "&'("}, // Assuming 1 has characters, though not in the image
        {'2', "ABC"},
        {'3', "DEF"},
        {'4', "GHI"},
        {'5', "JKL"},
        {'6', "MNO"},
        {'7', "PQRS"},
        {'8', "TUV"},
        {'9', "WXYZ"},
        {'0', " "} // Assuming 0 is space
    };

    /**
     * Processes the last group of button presses and appends the
     * correct character to the result.
     */
    private static void ProcessGroup(StringBuilder result, char lastChar, int count)
    {
        // If the lastChar was a valid, mappable key
        if (KeyMap.ContainsKey(lastChar))
        {
            string letters = KeyMap[lastChar];
            // Use (count - 1) as the index
            // Use the modulo operator (%) to handle wrap-around
            // (e.g., '2222' -> 'A')
            int index = (count - 1) % letters.Length;
            result.Append(letters[index]);
        }
    }

    /**
     * Translates an old phone pad input string into the corresponding text.
     */
    public static string OldPhonePad(string input)
    {
        // Use StringBuilder for efficient string manipulation
        var result = new StringBuilder();

        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        // State-tracking variables
        char lastChar = '\0'; // '\0' is the null character
        int count = 0;

        foreach (char c in input)
        {
            if (c == '#')
            {
                // SEND: Process the last group and stop
                ProcessGroup(result, lastChar, count);
                break; // Exit the loop
            }
            else if (c == '*')
            {
                // BACKSPACE: Process the last group first
                ProcessGroup(result, lastChar, count);
                // Reset state
                lastChar = '\0';
                count = 0;
                
                // Then remove the last character from the result
                if (result.Length > 0)
                {
                    result.Length--; // Efficiently removes the last char
                }
            }
            else if (c == ' ')
            {
                // PAUSE: Process the last group
                ProcessGroup(result, lastChar, count);
                // Reset state
                lastChar = '\0';
                count = 0;
            }
            else if (c == lastChar)
            {
                // SAME KEY: Increment count
                count++;
            }
            else // (c != lastChar)
            {
                // NEW KEY: Process the *previous* group first
                ProcessGroup(result, lastChar, count);
                
                // Then, start the new group
                lastChar = c;
                count = 1;
            }
        }

        return result.ToString();
    }

    // --- Main method for Testing ---
    public static void Main(string[] args)
    {
        Console.WriteLine("Testing OldPhonePad...");
        
        string test1 = "33#";
        Console.WriteLine($"'{test1}' => '{OldPhonePad(test1)}'"); // Expected: E

        string test2 = "227*#";
        Console.WriteLine($"'{test2}' => '{OldPhonePad(test2)}'"); // Expected: B

        string test3 = "4433555 555666#";
        Console.WriteLine($"'{test3}' => '{OldPhonePad(test3)}'"); // Expected: HELLO

        string test4 = "8 88777444666*664#";
        Console.WriteLine($"'{test4}' => '{OldPhonePad(test4)}'"); // Expected: G'?' (or similar, based on map)
        
        string test5 = "222 2 22#";
        Console.WriteLine($"'{test5}' => '{OldPhonePad(test5)}'"); // Expected: CAB
    }
}