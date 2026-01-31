using Legacy.Entities.Weapons;

namespace Legacy.Entities.Enemies
{
    public class Envy : DeathSeeker
    {
        private const decimal bonusHP = 15;
        private const decimal bonusDmg = 5;

        private decimal _lastHeroHP;
        private decimal _lastHeroDmg;
        public Envy()
        {
            Id = 2;
            IconColor = ConsoleColor.Magenta;
            Name = "Зависть";
            Type = "Искатель Смерти";
            OriginHP = Health = 20;
            OriginDmg = Damage = 1;
            Description = "В такие времена завидовать некому, но на рассудок вечность — не распространяется...\\ Искатель видит чужое счастье даже там, где его нет. Его безумие заставляет завидовать даже собственной тени, что лишь изредка над ним смеётся.";
            Special = $"Если ваше ОЗ растёт, то увеличивает своё ОЗ на [{bonusHP}].\\ Если ваш показатель урона растёт, то увеличивает свою силу на [{bonusDmg}].";

            LootWeapons.Add(new EnvyScythe());
            _lastHeroDmg = Core.Game.Hero.EquippedWeapon.Damage;
            _lastHeroHP = Core.Game.Hero.Health;
        }

        public override void Action(Actions action)
        {
            if(_lastHeroDmg < Core.Game.Hero.EquippedWeapon.Damage)
            {
                _lastHeroDmg = Core.Game.Hero.EquippedWeapon.Damage;
                Damage += bonusDmg;
                Core.Game.Logger.Log("Кто-то тебе страшно завидует...", ConsoleColor.DarkMagenta, true);
            }
            if (_lastHeroHP < Core.Game.Hero.Health)
            {
                _lastHeroHP = Core.Game.Hero.Health;
                Health += bonusHP;
                Core.Game.Logger.Log("Кто-то тебе страшно завидует...", ConsoleColor.DarkMagenta, true);

            }
            base.Action(action);
        }
    }
}
