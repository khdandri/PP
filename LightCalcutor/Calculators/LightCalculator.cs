using System;
using System.Collections.Generic;
using System.Text;
using LightCalcutor.Interfaces;

namespace LightCalcutor.Calculators
{
    public class LightCalculator : ICalculator
    {
        private readonly ICalculator _fullCalculator;

        public LightCalculator(ICalculator fullCalculator)
        {
            _fullCalculator = fullCalculator ?? throw new ArgumentNullException(nameof(fullCalculator));
        }

        public double Add(double a, double b)
        {
            if (a == 0)
            {
                Console.WriteLine("[LightCalculator] Правило: 0 + A = A");
                return b;
            }
            if (b == 0)
            {
                Console.WriteLine("[LightCalculator] Правило: A + 0 = A");
                return a;
            }

            return _fullCalculator.Add(a, b);
        }

        public double Subtract(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("[LightCalculator] Правило: A - 0 = A");
                return a;
            }
            if (a == 0)
            {
                Console.WriteLine("[LightCalculator] Правило: 0 - A = -A");
                return -b;
            }

            return _fullCalculator.Subtract(a, b);
        }

        public double Multiply(double a, double b)
        {
            if (a == 0 || b == 0)
            {
                Console.WriteLine("[LightCalculator] Правило: множення на 0 дає 0");
                return 0;
            }

            return _fullCalculator.Multiply(a, b);
        }

        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("[LightCalculator] Правило: B = 0 -> Exception");
                throw new DivideByZeroException("Помилка: ділення на нуль (B = 0).");
            }
            if (a == 0)
            {
                Console.WriteLine("[LightCalculator] Правило: 0 / B = 0 (де B != 0)");
                return 0;
            }

            return _fullCalculator.Divide(a, b);
        }
    }
}
