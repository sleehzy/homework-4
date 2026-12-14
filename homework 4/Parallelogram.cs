using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    public class Parallelogram : Figure
    {
        private double a, b;    // стороны
        private double angle;   // угол между ними в градусах

        public Parallelogram(double a, double b, double angle)
        {
            this.a = a;
            this.b = b;
            this.angle = angle;
        }

        public override double Area()
        {
            const double PI = 3.14159265358979;
            // переводим градусы в радианы и берём синус
            return a * b * Math.Sin(angle * PI / 180.0);
        }

        public override double Perimeter() => 2 * (a + b);
        public override string Name() => "Параллелограмм";
    }
}
