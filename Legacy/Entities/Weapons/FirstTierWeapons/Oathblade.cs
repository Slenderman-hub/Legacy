using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class Oathblade : Weapon, IPostSpecial
    {
        private const decimal destiny = 5;
        public Oathblade() 
        {
            Name = "Клятвенный клинок";
            OriginDmg = Damage = 4.5m;
            Description = "Судьба отвернулась от этого мира, еще столетия назад.\\ Впрочем, у неё всеравно есть свои любимчики.";
            Special = $"После убийства противника судьбой будет определено одно из следующих событий:\\ 1) Вы получите дополнительно [{destiny}] к максимальному здоровью.\\ 2) Вы будете ранены на [{destiny * 2}] урона.";
            InventoryColor = ConsoleColor.DarkRed;
        }
        public void PostCast(Hero hero, Enemy enemy)
        {
            int result = Random.Shared.Next(2);
            if(result == 0)
            {
                hero.MaxHealth += destiny;
                Core.Game.Logger.Log($"Судьба на вашей стороне",ConsoleColor.Green);
            }
            else
            {
                hero.Health -= destiny * 2;
                Core.Game.Logger.Log($"Судьба отвернулась от вас", ConsoleColor.DarkRed);
            }

        }
    }
}
