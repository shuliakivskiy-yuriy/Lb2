using System;
using Task5;

namespace Task5
{
    public class Director
    {
        public Character ConstructDreamHero(ICharacterBuilder builder)
        {
            return builder
                .SetName("Артур Безстрашний")
                .SetHeight(185.5)
                .SetBodyBuild("Атлетична")
                .SetHairColor("Блонд")
                .SetEyeColor("Блакитні")
                .SetClothing("Сяючі лицарські обладунки")
                .AddInventoryItem("Екскалібур")
                .AddInventoryItem("Щит Світла")
                .AddInventoryItem("Зілля лікування")
                .AddDeed("Врятував принцесу з вежі")
                .AddDeed("Нагодував бідних")
                .Build();
        }

        public Character ConstructArchEnemy(ICharacterBuilder builder)
        {
            return builder
                .SetName("Моргот Руйнівник")
                .SetHeight(210.0)
                .SetBodyBuild("Масивна, загрозлива")
                .SetHairColor("Лисий")
                .SetEyeColor("Палаючі червоні")
                .SetClothing("Темна мантія з шипами")
                .AddInventoryItem("Посох Темряви")
                .AddInventoryItem("Кільце Влади")
                .AddDeed("Спалив селище ельфів")
                .AddDeed("Вкрав древній артефакт")
                .Build();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Патерн 'Будівельник'\n");

            Director director = new Director();

            ICharacterBuilder heroBuilder = new HeroBuilder();
            Character dreamHero = director.ConstructDreamHero(heroBuilder);
            dreamHero.ShowInfo();

            ICharacterBuilder enemyBuilder = new EnemyBuilder();
            Character archEnemy = director.ConstructArchEnemy(enemyBuilder);
            archEnemy.ShowInfo();
        }
    }
}