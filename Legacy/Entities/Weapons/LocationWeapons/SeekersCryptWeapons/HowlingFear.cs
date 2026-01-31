using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Legacy.Entities.Weapons
{
    public class HowlingFear : Weapon, IPassiveSpecial
    {
        
        public HowlingFear()
        {
            Name = "Лицемерие";
            OriginDmg = Damage = 0;
            Description = "Кузнец этого меча боялся даже собственной тени, но когда дело касалось споров в таверне – ему не было равных!";
            Special = "Дополнительно наносит столько урона, сколько осталось до последнего уровня локации.";
            InventoryColor = ConsoleColor.DarkBlue;
        }

        public void PassiveCast(Hero hero)
        {
            Damage = OriginDmg + (Core.Game.Location.MaxLevel - Core.Game.Location.Level);
        }
    }
}
