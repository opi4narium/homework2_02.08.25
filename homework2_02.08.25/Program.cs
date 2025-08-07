using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите значение переменной a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введите значение переменной b: ");
        int b = int.Parse(Console.ReadLine());

        int result1 = (a - 1) / (b + 1);
        int result2 = ((b + a) * a) / 2;
        int result3 = (a % b) + (a ^ b);

        Console.WriteLine($"Результат (a - 1) / (b + 1) = {result1}");
        Console.WriteLine($"Результат ((b + a) * a) / 2 = {result2}");
        Console.WriteLine($"Результат (a % b) + (a ^ b) = {result3}");
    }
}