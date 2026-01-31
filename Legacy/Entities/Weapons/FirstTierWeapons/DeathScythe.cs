using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class DeathScythe : Weapon, IPassiveSpecial, IPreSpecial
    {
        private bool _buff = false;
        public DeathScythe()
        {
            Name = "Коса [??????]";
            OriginDmg = Damage = 1000;
            Description = "Странно, что эту забавную вещь можно найти в таком месте, но скорее всего это она вас нашла.\\ Только опытный Искатель Смерти может достойно распоряжаться этим оружием.";
            Special = "[Каждый ход]: Жуткое, но родное чувство, что за вашей спиной ходит [она], снижает ваши показатели ОЗ и максимального здоровья до [1].\\ Эффект начнет действовать после первого использования.";
            InventoryColor = ConsoleColor.DarkGray;
        }
        public void PassiveCast(Hero hero)
        {
            if (_buff)
            {
                if(hero.Health > 0)
                {
                    hero.MaxHealth = 1;
                    hero.Health = 1;
                }
                
            }
        }

        public void PreCast(Hero hero, Enemy enemy)
        {
            if (!_buff)
            {
                _buff = true;
                Core.Game.Logger.Log($"Вы чувствуете [её] присутствие...", ConsoleColor.DarkMagenta);
            }
            
        }
    }
}
