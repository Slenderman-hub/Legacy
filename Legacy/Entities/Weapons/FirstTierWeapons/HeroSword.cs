namespace Legacy.Entities.Weapons
{
    internal class HeroSword : Weapon, IPassiveSpecial
    {
        private const decimal bonusDmg = 0.3m;

        private int _curentLevel;
        public HeroSword()
        {
            Name = "Меч Героя";
            OriginDmg = Damage = 2;
            Description = "Герой не боится Смерти, а вот [она] их еще как...\\ Впрочем, это все слухи.";
            Special = $"Улучшается на дополнительные [{bonusDmg}] урона, каждый переход на следующий этаж.";
            InventoryColor = ConsoleColor.DarkBlue;

            _curentLevel = Core.Game.Location.Level;

        }
        public void PassiveCast(Hero hero)
        {
            if (_curentLevel != Core.Game.Location.Level)
            {
                OriginDmg = Damage++;
                Core.Game.Logger.Log($"О вас слагают легенды...",ConsoleColor.Cyan);
                _curentLevel = Core.Game.Location.Level;

            }
        }
    }

}
