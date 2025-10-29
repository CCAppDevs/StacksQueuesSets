using System.Collections;
using System.Text.RegularExpressions;

namespace StacksQueuesSets
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // generate a list of paths of all txt files in data directory

            // how do i get a list of files in a directory?

            string targetDir = "Data";
            List<string> files = new List<string>();

            try
            {
                // get all files here
                files = Directory.GetFiles(targetDir).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unknown error, see message: {ex.Message}");
            }

            TextAnalysis analyzer = new TextAnalysis(files);
            analyzer.GetTopWords();
        }
    }
}
