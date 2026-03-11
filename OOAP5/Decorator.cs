using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP5
{
    // Базовий інтерфейс персонажа
    public interface ICharacter
    {
        string Name { get; }
        double GetStrength();
        double GetDefense();
    }

    // Базові класи
    public class Human : ICharacter
    {
        public string Name => "Людина";
        public double GetStrength() => 10.0;
        public double GetDefense() => 5.0;
    }

    public class Troll : ICharacter
    {
        public string Name => "Троль";
        public double GetStrength() => 20.0;
        public double GetDefense() => 15.0;
    }

    public class Orc : ICharacter
    {
        public string Name => "Орк";
        public double GetStrength() => 30.0;
        public double GetDefense() => 10.0;
    }

    // Декоратор
    public abstract class EquipmentDecorator : ICharacter
    {
        protected ICharacter _character;
        public EquipmentDecorator(ICharacter character) => _character = character;
        public virtual string Name => _character.Name;
        public abstract double GetStrength();
        public abstract double GetDefense();
    }

    // Конкретні декоратори зброї
    public class WeaponDecorator : EquipmentDecorator
    {
        private double _bonus;
        private string _wName;
        public WeaponDecorator(ICharacter c, string name, double power) : base(c)
        {
            _wName = name; _bonus = power;
        }
        public override string Name => $"{_character.Name} з {_wName}";
        public override double GetStrength() => _character.GetStrength() + _bonus;
        public override double GetDefense() => _character.GetDefense();
    }

    // Декоратори захисту
    public class ArmorDecorator : EquipmentDecorator
    {
        private double _defBonus;
        public ArmorDecorator(ICharacter c, string name, double def) : base(c)
        {
            _defBonus = def;
        }
        public override double GetStrength() => _character.GetStrength();
        public override double GetDefense() => _character.GetDefense() + _defBonus;
    }
}
