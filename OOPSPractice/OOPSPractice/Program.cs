namespace OOPSPractice
{
    /// <summary>
    /// Abstract class example
    /// </summary>
    public abstract class Shape
    {
        public string Name;
        public abstract double GetArea();      // no implementation - must be overridden
        public void Describe()                 // regular, concrete method
            => Console.WriteLine($"{Name}: Area = {GetArea()}");
    }

    public class Circle : Shape
    {
        public double Radius;
        public override double GetArea() => Math.PI * Radius * Radius;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Shape c = new Circle { Name = "MyCircle", Radius = 3 };
            c.Describe();

            //Test Singleton Pattern
            UploadService uploadService1 = UploadService.Instance();
            UploadService uploadService2 = UploadService.Instance();
            //It returns true because both variables point to the same instance
            Console.WriteLine(object.ReferenceEquals(uploadService1, uploadService2));

        }
    }
}
