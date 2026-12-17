namespace VanocniDilna;

public class Darek
{
    private List<string> _listDarku;

    public Darek()
    {
        _listDarku = new List<string>();
    }
    

    public void NacteniDarku()
    {
        string input = "";
        bool isEnd = false;
        Console.WriteLine("Nacti Darky");
        while (isEnd == false)
        {
            Console.Write("> ");
            input = Console.ReadLine();
            if (input == null)

        {
                isEnd = true;
            }
            else
            {
                _listDarku.Add(input);
            }
        }
    }
}