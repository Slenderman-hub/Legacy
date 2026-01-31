using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class Glaive : Weapon, IPreSpecial
    {
        private const int heroStagger = -2;
        public Glaive()
        {
            Name = "Глефа";
            OriginDmg = Damage = 3.4m;
            Description = "Держать дистанцию это важный принцип воинского подмастерья. Впрочем, есть ли до него дело такому как ты?";
            Special = $"Каждый удар, добавляет вам [{heroStagger}] ошеломления.";
            InventoryColor = ConsoleColor.Cyan;

        }
        public void PreCast(Hero hero, Enemy enemy)
        {
            hero.Stagger -= 2;
        }
    }
}
