namespace _20._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the path to the file containing the grades:");
            string inputFile = "";
            while (string.IsNullOrEmpty(inputFile))
            {
                inputFile = Console.ReadLine();
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine("File not found");
                    inputFile = "";
                }
            }
            var nomiMemorizzati = File.ReadAllLines(inputFile);
            Array.Sort(nomiMemorizzati);
            File.WriteAllLines(inputFile, nomiMemorizzati);
        }
    }
}
