namespace VanocniDila;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!");
        Console.WriteLine("Napište co chcete na seznam pro Ježíška, prázdný řádek ukončí psaní.");
        List<string> dareks = new List<string>();
        Console.WriteLine(NacteniDarku(dareks));
    }

    static string NacteniDarku(List<string>dareks)
    {
        string darky = " ";
        while (darky != "")
        {
            darky = Console.ReadLine();
            if (darky!="")
            {
                dareks.Add(darky);
            }
        }
        for (int i = 0; i < dareks.Count; i++)
        {
                Console.WriteLine($"{i+1}. {dareks[i]}");
        }

        return $"Napsali jste si o {dareks.Count} dárků.";
    }
}