using Legacy.Entities.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Legacy.Entities.Weapons
{
    public class Sickles : Weapon, IPostSpecial
    {
        private const int MaxStack = 4;

        private int _currentStack = 0;
        public Sickles()
        {
            Name = "Серпы";
            OriginDmg = Damage = 1;
            Description = "Эпоха вечности обещает небывалый урожай душ — собирать-то их больше некому.\\ Впрочем, наследнику редко когда было дело до фермерских забот. Свои мысли на уме!\\ Ну, а что до васааааааа... Пора браться за работу.";
            Special = $"Каждый удар увеличивает урон на [{OriginDmg}]. После {MaxStack - 1} удара, урон сбрасывается до начального.";
            InventoryColor = ConsoleColor.White;
        }

        public void PostCast(Hero hero, Enemy enemy)
        {
            if(_currentStack == MaxStack)
            {
                Damage = OriginDmg;
                _currentStack = 0;
            }
            else
            {
                Damage += OriginDmg;
                _currentStack++;
            }
        }
    }
}
