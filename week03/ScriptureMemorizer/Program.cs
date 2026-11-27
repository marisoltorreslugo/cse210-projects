
// **** Showing Creativity and Exceeding Requirements ****
// 1. The program works with a library of scriptures rather than just one. It selects scriptures at random to present to the user.
// 2. The program loads the scriptures from a files.
// 3. Exceptions were added to handle errors related to file loading.

using System.IO;

class Program
{
    static void Main(string[] args)
    {
        //Reference reference = new Reference("Proverbs", 3, 5, 6);
        //string text = "Trust in the Lord with all thine heart; and lean not unto thine own understanding. In all thy ways acknowledge him, and he shall direct thy paths.";
        //Scripture scripture = new Scripture(reference, text);
        ScriptureLibrary library = new ScriptureLibrary();
        try
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "scriptures.txt");

            library.LoadFromFile(filePath);

            Scripture scripture = library.GetRandomScripture();

            while (true)
            {
                Console.Clear();
                Console.WriteLine(scripture.GetDisplayText());

                if (scripture.IsCompletelyHidden())
                {
                    break;
                }

                Console.WriteLine("\nPress enter to continue or type 'quit' to finish: ");
                string answer = Console.ReadLine() ?? "quit";

                if (answer.Trim().ToLower() == "quit")
                {
                    break;
                }
                scripture.HideRandomWords(3);
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Scriptures file was not found.");
        }
        catch (Exception error)
        {
            Console.WriteLine($"Error: {error.Message}");
        }

    }
}