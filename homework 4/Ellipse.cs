using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    public class Ellipse : Figure
    {
        private double a, b;   // полуоси

        public Ellipse(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public override double Area()
        {
            const double PI = 3.14159265358979;
            return PI * a * b;
        }

        public override double Perimeter()
        {
            // Простой приближённой формулы достаточно
            const double PI = 3.14159265358979;
            return PI * (3 * (a + b) - Math.Sqrt((3 * a + b) * (a + 3 * b)));
        }

        public override string Name() => "Эллипс";
    }
}
