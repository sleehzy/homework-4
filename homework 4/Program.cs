using System.Drawing;
using System.Text;

namespace homework_4
{
    internal class Program
    {
        static void Main()
        {
            
            CompositeFigure all = new CompositeFigure();   

            while (true)
            {
                Console.WriteLine("\n===== МЕНЮ =====");
                Console.WriteLine("1. Треугольник");
                Console.WriteLine("2. Квадрат");
                Console.WriteLine("3. Ромб");
                Console.WriteLine("4. Прямоугольник");
                Console.WriteLine("5. Параллелограмм");
                Console.WriteLine("6. Трапеция");
                Console.WriteLine("7. Круг");
                Console.WriteLine("8. Эллипс");
                Console.WriteLine("9. Показать составную фигуру");
                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");

                int choice = int.Parse(Console.ReadLine());
                if (choice == 0) break;

                Figure f = null;

                if (choice == 1)
                {
                    Console.Write("Введите 3 стороны через пробел: ");
                    string[] s = Console.ReadLine().Split(' ');
                    f = new Triangle(double.Parse(s[0]), double.Parse(s[1]), double.Parse(s[2]));
                }
                else if (choice == 2)
                {
                    Console.Write("Введите сторону квадрата: ");
                    f = new Square(double.Parse(Console.ReadLine()));
                }
                else if (choice == 3)
                {
                    Console.Write("Введите 2 диагонали через пробел: ");
                    string[] s = Console.ReadLine().Split(' ');
                    f = new Rhombus(double.Parse(s[0]), double.Parse(s[1]));
                }
                else if (choice == 4)
                {
                    Console.Write("Введите 2 стороны через пробел: ");
                    string[] s = Console.ReadLine().Split(' ');
                    f = new Rectangle(double.Parse(s[0]), double.Parse(s[1]));
                }
                else if (choice == 5)
                {
                    Console.Write("Введите 2 стороны и угол (градусы) через пробел: ");
                    string[] s = Console.ReadLine().Split(' ');
                    f = new Parallelogram(double.Parse(s[0]), double.Parse(s[1]), double.Parse(s[2]));
                }
                else if (choice == 6)
                {
                    Console.Write("Введите основания, высоту и 2 боковые стороны через пробел: ");
                    string[] s = Console.ReadLine().Split(' ');
                    f = new Trapezoid(double.Parse(s[0]), double.Parse(s[1]),
                                      double.Parse(s[2]), double.Parse(s[3]), double.Parse(s[4]));
                }
                else if (choice == 7)
                {
                    Console.Write("Введите радиус: ");
                    f = new Circle(double.Parse(Console.ReadLine()));
                }
                else if (choice == 8)
                {
                    Console.Write("Введите 2 полуоси через пробел: ");
                    string[] s = Console.ReadLine().Split(' ');
                    f = new Ellipse(double.Parse(s[0]), double.Parse(s[1]));
                }
                else if (choice == 9)
                {
                    Console.WriteLine("\nСоставная фигура:");
                    Console.WriteLine("  Количество частей: " + all.Count);
                    Console.WriteLine("  Площадь:  " + all.Area());
                    Console.WriteLine("  Периметр: " + all.Perimeter());
                    continue;
                }

                // если фигура создана — показываем и добавляем в составную
                if (f != null)
                {
                    Console.WriteLine("Добавлено: " + f.Name());
                    Console.WriteLine("  Площадь:  " + f.Area());
                    Console.WriteLine("  Периметр: " + f.Perimeter());
                    all.Add(f);
                }
            }

            Console.WriteLine("Программа завершена.");
        }
    }
}

