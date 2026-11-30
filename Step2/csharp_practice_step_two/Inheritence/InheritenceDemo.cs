using System;

namespace family
{
    class Parent
    {
        public string ParentName { get; set; }

        public void showParentMessage()
        {
            Console.WriteLine($"Hello {ParentName}, the parent");
        }

        public Parent(string name)
        {
            Console.WriteLine("I am parent class constructor");

            Console.WriteLine($"I am child {name}");
        }
    }

    class Child : Parent
    {
        public string ChildName { get; set; }

        

        public void showChildMessage()
        {
            var thisChild = this;
            Console.WriteLine($"Hello, I am {this.ChildName}, child");
            Console.WriteLine($"Hello, I am {this.ParentName}, Parent");

            Console.WriteLine($"Hello, I am parent {base.ParentName}, from child class");
            Console.WriteLine($"Hello {ChildName}, the child");
        }

        public Child(string name) : base(name)
        {
            Console.WriteLine("I am child class constructor");
        }
    }

    class Program
    {
        static void Main()
        {
            Child child1 = new Child("Jr Manu");
            child1.ChildName = "Jr John";
            child1.ParentName = "Sr John";


            child1.showParentMessage();
            child1.showChildMessage();
        }
    }
}