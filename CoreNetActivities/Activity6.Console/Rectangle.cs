namespace CSharp.Activity.Polymorphism
{
    public class Rectangle : Shape, IPrintable
    {
        public double Length { get; protected set; }

        public double Width { get; protected set; }

        public Rectangle(double length, double width)
        {
            if (length < 0 || width < 0)
            {
                throw new ArgumentException("Length and width cannot be negative.");
            }

            Length = length;
            Width = width;
        }

        public override void CalculateArea()
        {
            Area = Length * Width;
        }

        public void Print()
        {
            Console.WriteLine($"Rectangle area: {Area}");
        }
    }
}