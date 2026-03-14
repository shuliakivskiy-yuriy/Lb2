using System;
using Task4;

namespace Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Патерн 'Прототип'\n");

            Virus child1 = new Virus(0.1, 1, "Child-A", "Covid-19");
            Virus child2 = new Virus(0.2, 2, "Child-B", "Covid-19");
            Virus child3 = new Virus(0.15, 1, "Child-C", "Covid-19");

            Virus parent1 = new Virus(1.5, 10, "Parent-X", "Covid-19");
            parent1.Children.Add(child1);
            parent1.Children.Add(child2);

            Virus parent2 = new Virus(1.2, 8, "Parent-Y", "Covid-19");
            parent2.Children.Add(child3);

            Virus grandParent = new Virus(5.0, 30, "Grandpa-Omega", "Covid-19");
            grandParent.Children.Add(parent1);
            grandParent.Children.Add(parent2);

            Console.WriteLine("--- ОРИГІНАЛЬНЕ СІМЕЙСТВО ---");
            grandParent.PrintVirusTree();

            Console.WriteLine("\nКлонуємо головного віруса...");
            Virus clonedGrandParent = (Virus)grandParent.Clone();

            Console.WriteLine("Змінюємо ім'я одного з 'батьків' (Parent-X -> Mutated-X) в ОРИГІНАЛІ...\n");
            grandParent.Children[0].Name = "Mutated-X";

            Console.WriteLine("--- ПІСЛЯ МУТАЦІЇ ---");
            grandParent.PrintVirusTree();

            Console.WriteLine("\n--- КЛОН ---");
            clonedGrandParent.PrintVirusTree();

            Console.ReadLine();
        }
    }
}