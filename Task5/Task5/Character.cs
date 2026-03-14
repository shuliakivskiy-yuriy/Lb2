using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    public class Character
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public double Height { get; set; }
        public string BodyBuild { get; set; }
        public string HairColor { get; set; }
        public string EyeColor { get; set; }
        public string Clothing { get; set; }
        public List<string> Inventory { get; set; } = new List<string>();
        public List<string> Deeds { get; set; } = new List<string>();

        public void ShowInfo()
        {
            Console.WriteLine($"\n=== {Type}: {Name} ===");
            Console.WriteLine($"- Зріст: {Height} см | Статура: {BodyBuild}");
            Console.WriteLine($"- Очі: {EyeColor} | Волосся: {HairColor}");
            Console.WriteLine($"- Одяг: {Clothing}");
            Console.WriteLine($"- Інвентар: {string.Join(", ", Inventory)}");
            Console.WriteLine($"- Список справ ({Type.ToLower()}): {string.Join(", ", Deeds)}");
        }
    }

    public interface ICharacterBuilder
    {
        ICharacterBuilder SetName(string name);
        ICharacterBuilder SetHeight(double height);
        ICharacterBuilder SetBodyBuild(string build);
        ICharacterBuilder SetHairColor(string hairColor);
        ICharacterBuilder SetEyeColor(string eyeColor);
        ICharacterBuilder SetClothing(string clothing);
        ICharacterBuilder AddInventoryItem(string item);
        ICharacterBuilder AddDeed(string deed);
        Character Build();
    }
}
