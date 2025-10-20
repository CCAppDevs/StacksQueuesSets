using System.Collections;
using System.Text.RegularExpressions;

namespace StacksQueuesSets
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // I have a whole lot of text (presidential state of the union)
            // I want to see how frequently a particular word is said


            // dictionary<string, int>
            Dictionary<string, int> freqDist = new Dictionary<string, int>();

            string source = "The quick brown fox jumped over the fence. The fox was chasing a cat.";

            // strip special characters
            string modifiedString = Regex.Replace(source, "[^a-z0-9 ]", "", RegexOptions.IgnoreCase).ToLower();

            Console.WriteLine(modifiedString);

            string[] words = modifiedString.Split(" ");

            foreach (string word in words)
            {
                Console.WriteLine($"{word}");

                if (!freqDist.ContainsKey(word))
                {
                    freqDist[word] = 0;
                }

                // add the word to the dictionary.
                freqDist[word] += 1;
            }

            // The - 1
            // quick - 1
            // ...
            // cat. - 1
        }
    }
}
