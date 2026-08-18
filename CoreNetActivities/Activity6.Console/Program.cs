namespace CSharp.Activity.Polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a Circle object
            Circle circle = new Circle(5);

            // Calculate and print Circle area
            circle.CalculateArea();
            circle.Print();

            // Create a Rectangle object
            Rectangle rectangle = new Rectangle(10, 5);

            // Calculate and print Rectangle area
            rectangle.CalculateArea();
            rectangle.Print();

            // Keep console window open
            Console.ReadLine();
        }
    }
}