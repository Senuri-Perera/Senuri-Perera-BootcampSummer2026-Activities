namespace CSharp.Activity.Polymorphism
{
    public class Circle : Shape, IPrintable
    {
        public double Radius { get; protected set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override void CalculateArea()
        {
            Area = Math.PI * Radius * Radius;
        }

        public void Print()
        {
            Console.WriteLine($"Circle area: {Area}");
        }
    }
}