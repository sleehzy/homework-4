using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    public class Trapezoid : Figure
    {
        private double a, b;   // основания
        private double h;      // высота
        private double c, d;   // боковые стороны

        public Trapezoid(double a, double b, double h, double c, double d)
        {
            this.a = a;
            this.b = b;
            this.h = h;
            this.c = c;
            this.d = d;
        }

        public override double Area() => (a + b) / 2 * h;
        public override double Perimeter() => a + b + c + d;
        public override string Name() => "Трапеция";
    }
}
