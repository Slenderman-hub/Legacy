using Legacy.Entities.Enemies;
namespace Legacy.Entities.Weapons
{
    internal class TwinFaith : Weapon, IPreSpecial, IPostSpecial
    {
        private int _hit = 0;
        public TwinFaith()
        {
            Name = "Двойная Вера";
            OriginDmg = Damage = 2;
            Description = "Верить или не верить? Вот в чём урон.\\ Этот парный клинок не любит еретиков, оттого ваши с ним пляски – иронично смешны.";
            Special = "Каждый второй удар имеет [2х] кратный урон, но есть шанс, что он не нанесёт урона.\\ После убийства врага, вы восстановите ОЗ равное урону удара.";
            InventoryColor = ConsoleColor.Yellow;
        }


        public void PreCast(Hero hero, Enemy enemy)
        {
            if (_hit == 1)
            {
                if(Random.Shared.Next(0, 4) == 0)
                    Damage = 0;
                else
                    Damage = OriginDmg * 2;
                _hit = 0;
            }
            else
                _hit = 1;
        }
        public void PostCast(Hero hero, Enemy enemy)
        {
            if (enemy.Health <= 0)
                hero.Heal(Damage);
            Damage = OriginDmg;
        }
    }
}
