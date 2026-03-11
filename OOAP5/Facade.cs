using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOAP5
{
    public class GameFacade
    {
        public List<ICharacter> Characters = new List<ICharacter>();

        public ICharacter CreateCharacter(string race, string weapon, string armor)
        {
            ICharacter character;
            switch (race)
            {
                case "Троль":
                    character = new Troll();
                    break;
                case "Орк":
                    character = new Orc();
                    break;
                default:
                    character = new Human();
                    break;
            }

            if (!string.IsNullOrEmpty(weapon))
            {
                double p = weapon == "Сокира" ? 25 : weapon == "Меч" ? 15 : 10;
                character = new WeaponDecorator(character, weapon, p);
            }

            if (!string.IsNullOrEmpty(armor))
            {
                double d = armor == "Металевий щит" ? 20 : 10;
                character = new ArmorDecorator(character, armor, d);
            }

            Characters.Add(character);
            return character;
        }

        public string GetAnalysis(ICharacter target)
        {
            var res = $"Аналіз для: {target.Name}\n";
            res += $"Сила: {target.GetStrength()}, Захист: {target.GetDefense()}\n\n";

            var stronger = Characters.Where(c => c != target && c.GetStrength() > target.GetStrength());
            res += "Сильніші: " + (stronger.Any() ? string.Join(", ", stronger.Select(s => s.Name)) : "немає") + "\n\n";

            int[] hits = { 1, 5, 10 };
            foreach (var h in hits)
            {
                var victims = Characters.Where(c => c != target && (target.GetStrength() * h) > c.GetDefense());
                res += $"За {h} уд. переможе: " + (victims.Any() ? string.Join(", ", victims.Select(v => v.Name)) : "нікого") + "\n";
            }
            return res;
        }
    }
}
