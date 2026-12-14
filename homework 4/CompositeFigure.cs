using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    
    public class CompositeFigure : Figure
    {
        private List<Figure> parts = new List<Figure>();   // список частей

        public void Add(Figure f)
        {
            parts.Add(f);
        }

        public int Count => parts.Count;

        public override double Area()
        {
            double sum = 0;
            foreach (Figure f in parts)
                sum += f.Area();
            return sum;
        }

        public override double Perimeter()
        {
            double sum = 0;
            foreach (Figure f in parts)
                sum += f.Perimeter();
            return sum;
        }

        public override string Name() => "Составная фигура";
    }
}
