using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class SlothHammer : Weapon
    {
        private const int stagger = 3;
        private bool _buff = false;
        
        public SlothHammer()
        {
            Name = "Молот Уныния";
            OriginDmg = Damage = 10;
            Description = "Как там говорится, ударил — отбежал?\\ Тяжесть греха не позволит вам долго думать о своих целях.";
            Special = $"[Раз в 2 хода][Экипирован]: Накладывает герою [{stagger}] единиц ошеломления.";
            IconColor = ConsoleColor.DarkBlue;
        }
        public void PassiveCast(Hero hero)
        {
            if (hero.EquippedWeapon == this)
                if (_buff)
                {
                    _buff = false;
                    hero.Stagger += stagger;
                }
                else
                    _buff = true;

        }
        public void PreCast(Hero hero, Enemy enemy)
        {
            enemy.Stagger++;
        }
    }
}
