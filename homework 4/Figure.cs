using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework_4
{
    public abstract class Figure
    {
        // abstract = "метод не реализован, наследник обязан написать свой"
        public abstract double Area();       // площадь
        public abstract double Perimeter();  // периметр
        public abstract string Name();       // название фигуры
    }
}
