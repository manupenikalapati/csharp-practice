using System;

namespace StaticAndNonStaticInstantiate
{
    public static class StaticClass
    {
        public static void PrintMessage()
        {
            Console.WriteLine("This is a static class method");
        }
    }

    public class NonStaticClass
    {
        public void PrintMessage()
        {
            Console.WriteLine("This is a non static class method");
        }
    }

    class Program
    {
        static void Main()
        {
            StaticClass.PrintMessage();
            NonStaticClass nonStaticObj = new NonStaticClass();
            nonStaticObj.PrintMessage();

        }
    }
}