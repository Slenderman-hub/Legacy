using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class WrathClaws : Fist, IPassiveSpecial
    {
        private const decimal bonusDamage = 1;

        private bool _isPickUp = true;
        private Enemy _currentEnemy = new Enemy();

        public WrathClaws()
        {
            InventoryColor = ConsoleColor.DarkYellow;
            Name = "Когти Гнева";
            OriginDmg = Damage = 1;
            Description = "Ваши кисти настолько пылают, что на них проросли когти.\\ Из-за тяжести греха, вы болеe не способны восстанавливаться после убийства врага голыми руками.";
            Special = $"Каждый удар по врагу, временно увеличивает урон оружия на [{bonusDamage}].";
        }

        public void PassiveCast(Hero hero)
        {
            if (_isPickUp)
            {
                _isPickUp = false;
                Core.Game.Hero.Inventory.Weapons[0] = this;
                Core.Game.Hero.EquippedWeapon = this;
            }
        }

        public override void PostCast(Hero hero, Enemy enemy)
        {
            if (_currentEnemy == enemy)
                Damage += bonusDamage;
            else
            {
                Damage = OriginDmg;
                _currentEnemy = enemy;
            }
        }
    }
}
