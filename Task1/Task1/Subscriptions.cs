using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public interface ISubscription
    {
        decimal MonthlyFee { get; }
        int MinimumPeriodInMonths { get; }
        List<string> Channels { get; }
        List<string> Features { get; }
        void ShowSubscriptionInfo();
    }

    public class DomesticSubscription : ISubscription
    {
        public decimal MonthlyFee => 9.99m;
        public int MinimumPeriodInMonths => 1;
        public List<string> Channels => new List<string> { "1+1", "ICTV", "Новий канал", "СТБ" };
        public List<string> Features => new List<string> { "HD якість", "Доступ на 2 пристроях" };

        public void ShowSubscriptionInfo()
        {
            Console.WriteLine($"[Домашня підписка] Ціна: {MonthlyFee}$, Мін. період: {MinimumPeriodInMonths} міс.");
        }
    }

    public class EducationalSubscription : ISubscription
    {
        public decimal MonthlyFee => 4.99m;
        public int MinimumPeriodInMonths => 12;
        public List<string> Channels => new List<string> { "Discovery", "National Geographic", "History" };
        public List<string> Features => new List<string> { "Офлайн доступ", "Додаткові матеріали" };

        public void ShowSubscriptionInfo()
        {
            Console.WriteLine($"[Освітня підписка] Ціна: {MonthlyFee}$, Мін. період: {MinimumPeriodInMonths} міс.");
        }
    }

    public class PremiumSubscription : ISubscription
    {
        public decimal MonthlyFee => 19.99m;
        public int MinimumPeriodInMonths => 3;
        public List<string> Channels => new List<string> { "Всі базові", "Netflix", "HBO", "Спортивні канали" };
        public List<string> Features => new List<string> { "4K якість", "Доступ на 5 пристроях", "Без реклами" };

        public void ShowSubscriptionInfo()
        {
            Console.WriteLine($"[Преміум підписка] Ціна: {MonthlyFee}$, Мін. період: {MinimumPeriodInMonths} міс.");
        }
    }
}
