using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    public class Circle : Figure
    {
        private double r;   // радиус

        public Circle(double r)
        {
            this.r = r;
        }

        public override double Area()
        {
            const double PI = 3.14159265358979;
            return PI * r * r;
        }

        public override double Perimeter()
        {
            const double PI = 3.14159265358979;
            return 2 * PI * r;
        }

        public override string Name() => "Круг";
    }
}
