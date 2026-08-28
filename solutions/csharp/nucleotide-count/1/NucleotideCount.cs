using System.IO.Pipelines;
using System.Reflection.Metadata.Ecma335;

using Xunit.Internal;

public static class NucleotideCount
{

    public static Dictionary<char, int>Count(string sequence)
    {

        // Initialize a new dictionary for each method call
        var counts = new Dictionary<char, int>
        {
            ['A'] = 0,
            ['C'] = 0,
            ['G'] = 0,
            ['T'] = 0
        };

        foreach (char nucleotide in sequence)
        {
            if (!counts.ContainsKey(nucleotide))
            {
                throw new ArgumentException($"Invalid nucleotide '{nucleotide}' found in sequence.");
            }

            counts[nucleotide]++;
        }

        return counts;
    }

    
}