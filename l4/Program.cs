class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Введите температуру в Цельсия (или 'exit' для выхода): ");
            string input = Console.ReadLine();

            if (input == "exit") break;

            double celsius = Convert.ToDouble(input);
            double fahrenheit = celsius * 9.0 / 5.0 + 32;

            Console.WriteLine($"Фаренгейт: {fahrenheit}");
        }
    }
}
