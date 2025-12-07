
namespace MyProject;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Console.WriteLine(TresorCode(".txt"));

    }


    private static int TresorCode(string fileName)
    {
        List<string> lines = ReadLines(fileName);
        int result = 0;

        int t = 50;

        int zeros = 0;

        foreach (var line in lines)
        {
            var direction = line[0];
            Console.WriteLine(direction);

            var tics = Int16.Parse(line.Substring(1));
            Console.WriteLine(tics);

        }

        return result;
    }
    
    private static List<string> ReadLines(string fileName)
    {
        string path = Path.Combine(Environment.CurrentDirectory, @"files\", fileName);
        return File.ReadAllLines(path).ToList();
    }
}