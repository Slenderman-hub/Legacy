namespace Legacy.Entities.Weapons
{
    public class FallenHeroShield : Weapon, IPassiveSpecial
    {
        private decimal _lastHeroHP;
        public FallenHeroShield()
        {
            Name = "Щит павшего героя";
            OriginDmg = Damage = 3;
            Description = "Настоящий герой, ныне лишь потеха для ваших раздумий.";
            Special = $"Пока экипирован, вы получаете только половину урона от любых повреждений.";
            InventoryColor = ConsoleColor.DarkCyan;

            _lastHeroHP = Core.Game.Hero.Health;
        }

        public void PassiveCast(Hero hero)
        {
            if (Core.Game.Hero.EquippedWeapon == this)
            {
                if (_lastHeroHP > hero.Health)
                {
                    decimal effect = (_lastHeroHP - hero.Health) * 0.5m;
                    hero.Heal(effect);
                    _lastHeroHP = hero.Health;

                }
                else
                    _lastHeroHP = hero.Health;
            }
            else
                _lastHeroHP = hero.Health;
        }
    }
}
