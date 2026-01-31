using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class Claymore : Weapon, IPostSpecial
    {
        private bool buff = false;
        public Claymore()
        {
            Name = "Клеймор";
            OriginDmg = Damage = 2m;
            Description = "Классический инструмент, для традиционной резни.";
            Special = "После убийства врага, следующий удар нанесет [3х] кратный урон.";
            InventoryColor = ConsoleColor.White;

        }

        public void PostCast(Hero hero, Enemy enemy)
        {
            if (buff)
            {
                Damage = OriginDmg;
                buff = false;
            }
            if(enemy.Health <= 0)
            {
                Damage *= 3;
                buff = true;
                Core.Game.Logger.Log($"Вашу десницу наполняет сила",ConsoleColor.Cyan);
            }
                
        }

    }
}
