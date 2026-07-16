using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryPatternExample
{
    public interface IShout
    {
         void speak();
    }
    internal class Tiger : IShout
    {
        public void speak()
        {
            Console.WriteLine("Roar ....");
        }
    }

    internal class Lion : IShout
    {
        public void speak()
        {
            Console.WriteLine("Roarrrrrrrr ....");
        }
    }
    internal class Monkey : IShout
    {
        public void speak()
        {
            Console.WriteLine("Aoooon Aoooon Wrrrrrrrr ....");
        }
    }

    internal class Cat : IShout
    {
        public void speak()
        {
            Console.WriteLine("Meow.. Meow.. Meow........");
        }
    }
}
