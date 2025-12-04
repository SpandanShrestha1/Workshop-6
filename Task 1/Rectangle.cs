namespace Task1;

public class Rectangle
{
    private static double length;
    private static double breadth;

    public static double Length
    {
        get { return length; }
        set { length = value; }
    }
    public static double Breadth
    {
        get { return breadth; }
        set { breadth = value; }
    }
    public static double GetArea() => Length * Breadth;
    public double GetPerimeter() => Length * 2 * Breadth;
    
}