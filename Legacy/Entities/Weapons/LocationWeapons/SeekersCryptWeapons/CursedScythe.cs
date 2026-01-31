using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class CursedScythe : Weapon, IPreSpecial
    {
        public CursedScythe()
        {
            Name = "Проклятая Коса";
            OriginDmg = Damage = 2;
            Description = "Издавна, в королевстве почитали косы. Считалось, что они приносят великую удачу. Им посвящали картины, а порой даже скульптуры.\\ Наследник считал эти традиции пережитком прошлого и мечтал подарить этим землям светлое будущее, без всяких пут старины.";
            Special = "Моментально убивает противника, если его уровень ОЗ упал ниже 1/4 от базового.";
            InventoryColor = ConsoleColor.Green;
        }

        public void PreCast(Hero hero, Enemy enemy)
        {
            if (enemy.Health < enemy.OriginHP * 0.25m)
                enemy.Health = 0;
        }
    }
}
