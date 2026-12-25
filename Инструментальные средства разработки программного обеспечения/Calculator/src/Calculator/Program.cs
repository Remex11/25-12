using System.Text;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Calc calc = new Calc();

            Console.WriteLine("Введите первое число");
            if (!double.TryParse(Console.ReadLine(), out double a))
            {
                Console.WriteLine("Нужно ввести число");
                return;
            }

            Console.WriteLine("Введите второе число");
            if (!double.TryParse(Console.ReadLine(), out double b))
            {
                Console.WriteLine("Нужно ввести число");
                return;
            }

            Console.WriteLine($"Сумма: {calc.Add(a, b)}");
            Console.WriteLine($"Разность: {calc.Subtract(a, b)}");
            Console.WriteLine($"Произведение: {calc.Multiply(a, b)}");

            if (b != 0)
            {
                Console.WriteLine($"Частное: {calc.Divide(a, b)}");
            }
        }
    }
}
