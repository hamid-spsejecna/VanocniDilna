namespace VanocniDilna;

class Program
{
    static void Main(string[] args)
    {
        List<string> darky = new List<string>();

        bool stop = false;

        while (stop != true)
        {
            Console.WriteLine($"Co jezisek nadeli?");
            string odpoved = Console.ReadLine();
            if (odpoved == " ")
            {
                stop = true;
            }

            darky.Add(odpoved);
        }

        foreach (var VARIABLE in darky)
        {
            Console.WriteLine($"{VARIABLE}");
        }
    }
}