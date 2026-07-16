namespace FactoryPatternExample
{
    /// <summary>
    /// Factory Design Pattern is a creational design pattern that provides an interface for creating objects in a superclass, 
    /// but allows subclasses to alter the type of objects that will be created. It is used when the client code needs to create objects 
    /// without knowing the exact class of the object that will be created.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            string animalType = "Lion";
            IAnimal factory = new AnimalFactory();
            var animal = factory.CreateAnimal(animalType);
            animal.speak();
        }
    }
}
