using System;
using Task1;

namespace Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Патерн 'Фабричний метод'\n");

            PurchasePlatform website = new WebSite();
            ISubscription sub1 = website.OrderSubscription(SubscriptionType.Premium);
            sub1.ShowSubscriptionInfo();

            Console.WriteLine(new string('-', 40));

            PurchasePlatform mobileApp = new MobileApp();
            ISubscription sub2 = mobileApp.OrderSubscription(SubscriptionType.Educational);
            sub2.ShowSubscriptionInfo();

            Console.WriteLine(new string('-', 40));

            PurchasePlatform managerCall = new ManagerCall();
            ISubscription sub3 = managerCall.OrderSubscription(SubscriptionType.Domestic);
            sub3.ShowSubscriptionInfo();

            Console.ReadLine();
        }
    }
}