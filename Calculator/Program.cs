using System;

public class Calculator
{
    public static void Main()
    {
        while (true)
        {
            Console.Write("Введите первое число: ");
            string? input = Console.ReadLine();
            if (input == null)
                break;

            double a = Convert.ToDouble(input);

            Console.Write("Введите второе число: ");
            input = Console.ReadLine();
            if (input == null)
                break;
            double b = Convert.ToDouble(input);

            Console.Write("Введите операцию (+ - * /): ");
            string? op = Console.ReadLine();
            if (op == null)
                break;

            while (b == 0 && op == "/")
            {
                Console.Write("Делить на ноль нельзя!!! Введите снова: ");
                op = Console.ReadLine();
            }

            double result = 0.0;
            switch (op)
            {
                case "+":
                    result = a + b;
                    break;
                case "-":
                    result = a - b;
                    break;
                case "*":
                    result = a * b;
                    break;
                case "/":
                    result = a / b;
                    break;
            }

            Console.WriteLine("Результат: " + result);
        }

	Console.WriteLine("");
        Console.WriteLine("Программа завершена.");
    }
}
