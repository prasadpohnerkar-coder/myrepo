using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryPatternExample
{
    interface IAnimal
    {
       IShout CreateAnimal(string animalType);
    }
    public class AnimalFactory : IAnimal
    {
        public IShout CreateAnimal(string animalType)
        {
            switch (animalType)
            {
                case "Lion":
                    return new Lion();
                case "Tiger":
                    return new Tiger();
                case "Monkey":
                    return new Monkey();
                case "Cat":
                    return new Cat();
                default:
                    throw new ArgumentException($"Unknown animal type: {animalType}", nameof(animalType));
            }
        }
    }
}
