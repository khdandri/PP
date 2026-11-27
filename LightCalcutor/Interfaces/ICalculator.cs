using System;
using System.Collections.Generic;
using System.Text;

namespace LightCalcutor.Interfaces
{
    public interface ICalculator
    {
        double Add(double a, double b);
        double Subtract(double a, double b);
        double Multiply(double a, double b);
        double Divide(double a, double b);
    }
}
