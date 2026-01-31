namespace Legacy.Entities.Weapons
{
    public class GriefTrident : Weapon, IPassiveSpecial
    {
        private decimal _lastHeroHP;
        public GriefTrident()
        {
            Name = "Трезубец Горя";
            OriginDmg = Damage = 1;
            Description = "Старая пословица Искателей гласит: \"Ум от горя не прибавится\". Они лукавят — урон прибавляется.\\ Вот только тяжесть греха будет вытягивать из вас душу по капле.";
            Special = $"[Экипирован]: При получении урона, он дополнительно будет вычтен из вашего максимального здоровья.\\ [Экипирован]: Урон оружия будет равняться удвоенному полученному урону, с момента экипировки.";
            IconColor = ConsoleColor.Cyan;

            _lastHeroHP = Core.Game.Hero.Health;
        }

        public void PassiveCast(Hero hero)
        {
            if (Core.Game.Hero.EquippedWeapon == this)
            {
                if (_lastHeroHP > hero.Health)
                {
                    decimal effect = _lastHeroHP - hero.Health;
                    hero.MaxHealth -= effect;
                    OriginDmg = Damage = (_lastHeroHP - hero.Health) * 2;

                    _lastHeroHP = hero.Health;
                    
                }else
                    _lastHeroHP = hero.Health;
            }
            else
                _lastHeroHP = hero.Health;

        }
    }
}
