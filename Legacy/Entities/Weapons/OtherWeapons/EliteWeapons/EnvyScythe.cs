using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class EnvyScythe :  Weapon, IPreSpecial
    {
        private int _cooldown = 0;
        private int _currentLevel = 0;
        public EnvyScythe()
        {
            Name = "Коса Зависти";
            OriginDmg = Damage = 0.1m;
            Description = "Отличное решение, для тех, кто грезит примерить на себе чужую маску.\\ Жаль только, что тяжесть греха не позволит вернуть родной лик";
            Special = "[Раз за 2 этажa]: При использовании, ваше максимальное здоровье будет иметь значение, соответствующее ОЗ врагa.\\ [Раз за 2 этажa]: При использовании, урон будет иметь значение равное показателю урона противника.";
            InventoryColor = ConsoleColor.DarkMagenta;
        }

        public void PreCast(Hero hero, Enemy enemy)
        {
            if (_currentLevel != Core.Game.Location.Level)
            {
                if(_cooldown == 0)
                {
                    OriginDmg = Damage = enemy.Damage;
                    hero.MaxHealth = enemy.Health;
                    hero.Heal(0);
                    Name = $"Коса Зависти [{enemy.Name}]";
                    _cooldown++;
                    Core.Game.Logger.Log($"Вы забываете себя...",ConsoleColor.DarkMagenta);
                }
                else
                {
                    _cooldown--;
                }
                _currentLevel = Core.Game.Location.Level;


            }
        }
    }
}
