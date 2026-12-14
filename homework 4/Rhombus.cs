using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    public class Rhombus : Figure
    {
        private double d1, d2;   // диагонали

        public Rhombus(double d1, double d2)
        {
            this.d1 = d1;
            this.d2 = d2;
        }

        public override double Area() => d1 * d2 / 2;

        public override double Perimeter()
        {
            // сторону ромба ищем по теореме Пифагора из половин диагоналей
            double side = Math.Sqrt((d1 / 2) * (d1 / 2) + (d2 / 2) * (d2 / 2));
            return 4 * side;
        }

        public override string Name() => "Ромб";
    }
}
