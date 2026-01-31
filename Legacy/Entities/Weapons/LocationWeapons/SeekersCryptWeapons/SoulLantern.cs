using Legacy.Entities.Enemies;
using Legacy.Entities.Items;

namespace Legacy.Entities.Weapons
{
    public class SoulLantern : Weapon, IPreSpecial
    {
        private List<Enemy> _currentStack = new List<Enemy>();
        public SoulLantern()
        {
            Name = "Фонарь Души";
            OriginDmg = Damage = 2;
            Description = "Коллекционирование душ это прямая дорога в ад, но для Искателей Смерти этот путь спасения закрыт.\\ К сожалению, вы профан в душевладении, поэтому все души которые вы получаете – прокляты";
            Special = "При использовании, выссасывает из врага душу. Позже, вы можете ее поглотить и исцелится.";
            InventoryColor = ConsoleColor.DarkCyan;
        }
        public void PreCast(Hero hero, Enemy enemy)
        {
            if (_currentStack.Contains(enemy))
                return;
            else
                _currentStack.Add(enemy);
            hero.Inventory.Items.Add(new CursedSoul(enemy.Name, enemy.OriginHP));
            Core.Game.Logger.Log($"Душа существа [{enemy.Name}] , ныне ему не служит",ConsoleColor.DarkCyan);
        }
        public class CursedSoul : Item
        {
            public string _enemyName = string.Empty;
            public decimal _healingEffect = 0;
            public CursedSoul(string enemyName, decimal healingEffect)
            {
                _enemyName = enemyName;
                _healingEffect = healingEffect;

                Name = $"Проклятая душа [{_enemyName}]";
                Description = $"Эта душа никогда не обретёт покой... Как и вы. Восстанавливает [{_healingEffect}] ОЗ, но ваша душа МОЖЕТ расколоться. Если случится раскол, ваше максимальное здоровье сократится вдвое";
                InventoryColor = ConsoleColor.DarkMagenta;

            }
            public override void UseOnEnemy(Enemy enemy)
            {
                base.UseOnEnemy(enemy);
                int result = Random.Shared.Next(0, 10);
                if (result == 9)
                {
                    enemy.Health -= enemy.Health / 2;
                    Core.Game.Logger.Log($"Душа [{enemy.Name}] раскололась", ConsoleColor.DarkCyan);
                }
                else
                {
                    enemy.Health += _healingEffect;
                    Core.Game.Logger.Log($"Душа [{enemy.Name}] наполнилась жизненной силой", ConsoleColor.DarkCyan);
                }

            }

            public override void UseOnHero(Hero hero)
            {
                base.UseOnHero(hero);
                int result = Random.Shared.Next(0, 10);
                if (result == 9)
                {
                    hero.MaxHealth = hero.MaxHealth / 2;
                    hero.Heal(0);
                    Core.Game.Logger.Log($"Вы чувствуете треск в глубине души", ConsoleColor.DarkCyan);
                }
                else
                {
                    hero.Heal(_healingEffect);
                    Core.Game.Logger.Log($"Вы чувствуете себя лучше", ConsoleColor.Cyan);
                }
            }
        }
    }
}
