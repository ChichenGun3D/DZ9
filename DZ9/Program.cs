using System;

namespace DZ9
{
    public interface IMovable
    {
        void MoveHorizontal(int delta);
        void MoveVertical(int delta);
        void ChangeColor(string newColor);
    }

    public abstract class Figure : IMovable
    {
        public string Color { get; set; }
        public bool IsVisible { get; set; }

        protected Figure(string color, bool isVisible)
        {
            Color = color;
            IsVisible = isVisible;
        }

        public virtual void MoveHorizontal(int delta)
        {
            Console.WriteLine($"{GetType().Name} сдвинута по горизонтали на {delta}");
        }

        public virtual void MoveVertical(int delta)
        {
            Console.WriteLine($"{GetType().Name} сдвинута по вертикали на {delta}");
        }

        public virtual void ChangeColor(string newColor)
        {
            Color = newColor;
            Console.WriteLine($"Цвет изменен на {Color}");
        }

        public void ShowState()
        {
            string visibility = IsVisible ? "видимая" : "невидимая";
            Console.WriteLine($"Фигура: {GetType().Name}, Цвет: {Color}, Состояние: {visibility}");
        }
    }

    public class Point : Figure
    {
        public Point(string color, bool isVisible) : base(color, isVisible) { }
    }

    public class Circle : Point
    {
        public double Radius { get; set; }

        public Circle(string color, bool isVisible, double radius) : base(color, isVisible)
        {
            Radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class Rectangle : Point
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(string color, bool isVisible, double width, double height) : base(color, isVisible)
        {
            Width = width;
            Height = height;
        }

        public double GetArea()
        {
            return Width * Height;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n--- Домашнее задание 10.1 ---");

            Circle circle = new Circle("Красный", true, 5.0);
            Rectangle rect = new Rectangle("Синий", false, 4.0, 6.0);

            circle.ShowState();
            Console.WriteLine($"Площадь круга: {circle.GetArea():F2}");
            circle.MoveHorizontal(10);
            circle.ChangeColor("Зеленый");
            circle.ShowState();

            Console.WriteLine();

            rect.ShowState();
            Console.WriteLine($"Площадь прямоугольника: {rect.GetArea()}");
            rect.MoveVertical(5);
            rect.ChangeColor("Желтый");
            rect.ShowState();
        }
    }
}