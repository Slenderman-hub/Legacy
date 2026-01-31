using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class Katana : Weapon, IPostSpecial
    {
        private const int stagger = 4;
        public Katana() 
        {
            Name = "Катана";
            OriginDmg = Damage = 6.66m;
            Description = "Только настоящий самурай может совладать с отвественностью, что несет этот клинок.";
            Special = $"Прорубает противника насквозь, тем самым меняя вас местами. Накладывает герою [{stagger}] ошеломления, после использования.";
            InventoryColor = ConsoleColor.Cyan;

        }
        public void PostCast(Hero hero, Enemy enemy)
        {
            if(enemy.Health > 0)
            {
                FloorSession.SwapPosition(hero, enemy);
                hero.Stagger += stagger;
                FloorSession.WriteNewPosition(hero.Icon, hero.Pos, ConsoleColor.Cyan);
                FloorSession.WriteNewPosition(enemy.Icon, enemy.Pos, enemy.IconColor);
            }
        }
    }
}
