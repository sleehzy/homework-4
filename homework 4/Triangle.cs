using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    public class Triangle : Figure
    {
        private double a, b, c;   // три стороны

        public Triangle(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public override double Area()
        {
            double p = (a + b + c) / 2;                       // полупериметр
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c)); // формула Герона
        }

        public override double Perimeter() => a + b + c;

        public override string Name() => "Треугольник";
    }
}
