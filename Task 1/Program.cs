using System;
using System.Drawing;

namespace  Task1;

class Program
{
    static void Main(string[] args)
    {
        // Rectangle r = new Rectangle();
        Rectangle.Length = 10;
        Rectangle.Breadth = 5;

        Console.WriteLine("Area: " + Rectangle.GetArea());
        // Console.WriteLine("Perimeter: " + Rectangle.GetPerimeter());
    }
}