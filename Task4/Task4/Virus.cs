using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    public class Virus : ICloneable
    {
        public double Weight { get; set; }
        public int Age { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }

        public List<Virus> Children { get; set; }

        public Virus(double weight, int age, string name, string species)
        {
            Weight = weight;
            Age = age;
            Name = name;
            Species = species;
            Children = new List<Virus>();
        }

        public object Clone()
        {
            Virus clone = (Virus)this.MemberwiseClone();

            clone.Children = new List<Virus>();

            foreach (var child in this.Children)
            {
                clone.Children.Add((Virus)child.Clone());
            }

            return clone;
        }

        public void PrintVirusTree(int indent = 0)
        {
            string indentation = new string('-', indent);
            Console.WriteLine($"{indentation}> Вірус: {Name} | Вид: {Species} | Вік: {Age} | Вага: {Weight}г");

            foreach (var child in Children)
            {
                child.PrintVirusTree(indent + 2);
            }
        }
    }
}
