using System;
namespace AnimalInheritance
{
    // base Class 
    class Animal
    {
        private string name; // only accessible within this class
        protected string type; //accessible from derived classes
        public string color;  // accessible from any class

        public void setName(string name)
        {
            this.name = name;
        }
        public virtual string getName()
        {
            return this.name;
        }
        public void setType(string type)
        {
            this.type = type;
        }
        public virtual string getType()
        {
            return this.type;
        }
    }
    class Giraffe : Animal
    {
        public int height;
        public int weight;
        public string habitat;

        //default constructor
        public Giraffe() :base()
        {
            height = 0;
            weight = 0;
            habitat = "";
        }
        //parameterized constructor
        public Giraffe(string name, string type, string color, int height, int weight, string habitat)
        {
            setName(name);
            this.type = type;
            this.color = color;
            this.height = height;
            this.weight = weight;
            this.habitat = habitat;
        }
        public override string getName()
        {
            return "Giraffe Name: " + base.getName();
        }
        public override string getType()
        {
            return "Animal Type: " + type;
        }
        public void DisplayGiraffeInfo()
        {
            Console.WriteLine(
                $"\n {getName()} \n {getType()} \n Color: {color} \n Height: {height} \n Weight: {weight} \n Habitat: {habitat}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Animal animal1 = new Animal();
            animal1.setName("Luna");
            animal1.setType("Cat");
            animal1.color = "Brown";

            Console.WriteLine(
                $"\nAnimal Information \n Name: {animal1.getName()} \n Type: {animal1.getType()} \n Color: {animal1.color}");

            Giraffe giraffe1 = new Giraffe();
            giraffe1.setName("Bingo");
            giraffe1.setType("Mammal");
            giraffe1.color = "Yellow";
            giraffe1.height = 18;
            giraffe1.weight = 2000;
            giraffe1.habitat = "Savana";

            giraffe1.DisplayGiraffeInfo();
        }
    }
}