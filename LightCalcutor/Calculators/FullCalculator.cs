using System;
using System.Collections.Generic;
using System.Text;
using LightCalcutor.Interfaces;

namespace LightCalcutor.Calculators
{
    public class FullCalculator : ICalculator
    {
        public double Add(double a, double b)
        {
            Console.WriteLine("[FullCalculator] Виконується стандартне додавання.");
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            Console.WriteLine("[FullCalculator] Виконується стандартне віднімання.");
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            Console.WriteLine("[FullCalculator] Виконується стандартне множення.");
            return a * b;
        }

        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Ділення на нуль неможливе.");
            }
            Console.WriteLine("[FullCalculator] Виконується стандартне ділення.");
            return a / b;
        }
    }
}
