class Program
{
    static void Main()
    {
        var dfa = new DFA();
        //Пример 1
        dfa.AddString("01", true);
        dfa.AddString("11", true);
        dfa.AddString("0", false);

        Console.WriteLine("Исходный ДКА:");
        dfa.Print();

        var min = dfa.Minimize();

        Console.WriteLine("\nМинимальный ДКА:");
        min.Print();

        //Пример 2
        dfa = new DFA();

        dfa.AddString("0", true);
        dfa.AddString("01", true);
        dfa.AddString("011", false);
        dfa.AddString("10", true);

        Console.WriteLine("Исходный ДКА:");
        dfa.Print();

        min = dfa.Minimize();

        Console.WriteLine("\nМинимальный ДКА:");
        min.Print();
        //Пример 3
        dfa = new DFA();

        dfa.AddString("0", true);
        dfa.AddString("00", true);
        dfa.AddString("01", true);

        Console.WriteLine("\nИсходный ДКА:");
        dfa.Print();

        min = dfa.Minimize();

        Console.WriteLine("\nМинимальный ДКА:");
        min.Print();
    }
}