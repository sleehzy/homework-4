using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    public class Square : Figure
    {
        private double a;   // сторона

        public Square(double a)
        {
            this.a = a;
        }

        public override double Area() => a * a;
        public override double Perimeter() => 4 * a;
        public override string Name() => "Квадрат";
    }
}
