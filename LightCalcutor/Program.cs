using System;
using LightCalcutor.Calculators;
using LightCalcutor.Interfaces;

namespace CalculatorLab
{
    

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ICalculator fullCalc = new FullCalculator();
            ICalculator lightCalc = new LightCalculator(fullCalc);

            Console.WriteLine("--- Тестування правил LightCalculator ---");
            Console.WriteLine($"5 + 0 = {lightCalc.Add(5, 0)}");
            Console.WriteLine($"0 + 7 = {lightCalc.Add(0, 7)}");
            Console.WriteLine($"8 - 0 = {lightCalc.Subtract(8, 0)}");
            Console.WriteLine($"0 - 4 = {lightCalc.Subtract(0, 4)}");
            Console.WriteLine($"9 * 0 = {lightCalc.Multiply(9, 0)}");
            Console.WriteLine($"0 * 3 = {lightCalc.Multiply(0, 3)}");
            Console.WriteLine($"0 / 5 = {lightCalc.Divide(0, 5)}");

            Console.WriteLine("\n--- Тестування делегування у FullCalculator ---");
            Console.WriteLine($"5 + 3 = {lightCalc.Add(5, 3)}");
            Console.WriteLine($"10 - 4 = {lightCalc.Subtract(10, 4)}");
            Console.WriteLine($"6 * 7 = {lightCalc.Multiply(6, 7)}");
            Console.WriteLine($"15 / 3 = {lightCalc.Divide(15, 3)}");

            Console.WriteLine("\n--- Тестування винятку при діленні на 0 ---");
            try
            {
                Console.WriteLine($"5 / 0 = {lightCalc.Divide(5, 0)}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Перехоплено виняток: {ex.Message}");
            }
        }
    }
}