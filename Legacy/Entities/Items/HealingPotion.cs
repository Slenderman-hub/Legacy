using Legacy.Entities.Enemies;

namespace Legacy.Entities.Items
{
    public class HealingPotion : Item 
    {
        private const int _healingEffect = 3;
        public HealingPotion() 
        {
            Name = "7# Подвиг Лекаря Шмякс";
            Description = $"Зловонный отвар, который на вкус, как толпа бегемотов.\\ Говорят, что те, кто пили этот отвар при смертельных случаях – расцветали.";
            Special = $"Восстанавливает [{_healingEffect}] ОЗ.";
            InventoryColor = ConsoleColor.Green;
        }

        public override void UseOnEnemy(Enemy enemy)
        {
            base.UseOnEnemy(enemy);
            if (enemy.Type == "Нежить")
            {
                enemy.Health = 1;
                Core.Game.Logger.Log($"Здоровье нежити, опустилось до минимального значения");

            }
            else
            {
                enemy.Health *= 2;
                enemy.IconColor = ConsoleColor.DarkGreen;
                enemy.LootItems.Add(new HealingPotion() { Name = "6# Подвиг Аптекаря Шмуньк", InventoryColor = ConsoleColor.DarkRed});
                enemy.LootItems.Add(new HealingPotion() { Name = "5# Подвиг Философа Чпеньк", InventoryColor = ConsoleColor.DarkRed });
                FloorSession.WriteNewPosition(enemy.Icon, enemy.Pos, enemy.IconColor);
                Core.Game.Logger.Log($"[{enemy.Name}] расцвёл и стал кратно живучее");

            }
            
        }

        public override void UseOnHero(Hero hero)
        {
            base.UseOnHero(hero);

            if (hero.Health < 2)
            {
                hero.MaxHealth += _healingEffect;
                hero.Heal(1.5m);
                Core.Game.Logger.Log($"Ваша душа цветёт и прорастает на дополнительные [{_healingEffect}] ОЗ", ConsoleColor.Green);
            }
            else 
            {
                hero.Heal(_healingEffect);
                Core.Game.Logger.Log($"Вам стало лучше, хоть отвар и так себе...",ConsoleColor.DarkGreen);
            }
            
        }


    }
}
