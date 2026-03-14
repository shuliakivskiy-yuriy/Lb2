using Task2;

namespace Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Патерн 'Абстрактна Фабрика'\n");

            Console.WriteLine("--- Замовлення техніки бренду IPhone ---");
            ITechFactory iphoneFactory = new IPhoneFactory();
            AssembleEcosystem(iphoneFactory);

            Console.WriteLine("\n--- Замовлення техніки бренду Xiaomi ---");
            ITechFactory xiaomiFactory = new XiaomiFactory();
            AssembleEcosystem(xiaomiFactory);

            Console.WriteLine("\n--- Замовлення техніки бренду Galaxy ---");
            ITechFactory galaxyFactory = new GalaxyFactory();
            AssembleEcosystem(galaxyFactory);

            Console.ReadLine();
        }

        static void AssembleEcosystem(ITechFactory factory)
        {
            var laptop = factory.CreateLaptop();
            var netbook = factory.CreateNetbook();
            var ebook = factory.CreateEBook();
            var smartphone = factory.CreateSmartphone();

            laptop.ShowDetails();
            netbook.ShowDetails();
            ebook.ShowDetails();
            smartphone.ShowDetails();
        }
    }
}