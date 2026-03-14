using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public enum SubscriptionType
    {
        Domestic,
        Educational,
        Premium
    }

    public abstract class PurchasePlatform
    {
        public abstract ISubscription CreateSubscription(SubscriptionType type);

        public ISubscription OrderSubscription(SubscriptionType type)
        {
            var subscription = CreateSubscription(type);
            Console.WriteLine("-> Підписку успішно оформлено.\n");
            return subscription;
        }
    }

    public class WebSite : PurchasePlatform
    {
        public override ISubscription CreateSubscription(SubscriptionType type)
        {
            Console.WriteLine("Веб-сайт: Обробка онлайн-оплати та створення підписки...");
            return type switch
            {
                SubscriptionType.Domestic => new DomesticSubscription(),
                SubscriptionType.Educational => new EducationalSubscription(),
                SubscriptionType.Premium => new PremiumSubscription(),
                _ => throw new ArgumentException("Невідомий тип підписки")
            };
        }
    }

    public class MobileApp : PurchasePlatform
    {
        public override ISubscription CreateSubscription(SubscriptionType type)
        {
            Console.WriteLine("Мобільний додаток: Авторизація через Google Play / App Store...");
            return type switch
            {
                SubscriptionType.Domestic => new DomesticSubscription(),
                SubscriptionType.Educational => new EducationalSubscription(),
                SubscriptionType.Premium => new PremiumSubscription(),
                _ => throw new ArgumentException("Невідомий тип підписки")
            };
        }
    }

    public class ManagerCall : PurchasePlatform
    {
        public override ISubscription CreateSubscription(SubscriptionType type)
        {
            Console.WriteLine("Дзвінок менеджеру: Підтвердження особистих даних по телефону...");
            return type switch
            {
                SubscriptionType.Domestic => new DomesticSubscription(),
                SubscriptionType.Educational => new EducationalSubscription(),
                SubscriptionType.Premium => new PremiumSubscription(),
                _ => throw new ArgumentException("Невідомий тип підписки")
            };
        }
    }
}
