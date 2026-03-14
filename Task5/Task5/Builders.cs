using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    public class HeroBuilder : ICharacterBuilder
    {
        private Character _character = new Character { Type = "Герой" };

        public ICharacterBuilder SetName(string name) { _character.Name = name; return this; }
        public ICharacterBuilder SetHeight(double height) { _character.Height = height; return this; }
        public ICharacterBuilder SetBodyBuild(string build) { _character.BodyBuild = build; return this; }
        public ICharacterBuilder SetHairColor(string hairColor) { _character.HairColor = hairColor; return this; }
        public ICharacterBuilder SetEyeColor(string eyeColor) { _character.EyeColor = eyeColor; return this; }
        public ICharacterBuilder SetClothing(string clothing) { _character.Clothing = clothing; return this; }

        public ICharacterBuilder AddInventoryItem(string item)
        {
            _character.Inventory.Add(item);
            return this;
        }

        public ICharacterBuilder AddDeed(string deed)
        {
            _character.Deeds.Add($"[Добро] {deed}");
            return this;
        }

        public Character Build()
        {
            Character result = _character;
            _character = new Character { Type = "Герой" };
            return result;
        }
    }

    public class EnemyBuilder : ICharacterBuilder
    {
        private Character _character = new Character { Type = "Лиходій" };

        public ICharacterBuilder SetName(string name) { _character.Name = name; return this; }
        public ICharacterBuilder SetHeight(double height) { _character.Height = height; return this; }
        public ICharacterBuilder SetBodyBuild(string build) { _character.BodyBuild = build; return this; }
        public ICharacterBuilder SetHairColor(string hairColor) { _character.HairColor = hairColor; return this; }
        public ICharacterBuilder SetEyeColor(string eyeColor) { _character.EyeColor = eyeColor; return this; }
        public ICharacterBuilder SetClothing(string clothing) { _character.Clothing = clothing; return this; }

        public ICharacterBuilder AddInventoryItem(string item)
        {
            _character.Inventory.Add(item);
            return this;
        }

        public ICharacterBuilder AddDeed(string deed)
        {
            _character.Deeds.Add($"[Зло] {deed}");
            return this;
        }

        public Character Build()
        {
            Character result = _character;
            _character = new Character { Type = "Лиходій" };
            return result;
        }
    }
}
