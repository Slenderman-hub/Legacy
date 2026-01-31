namespace Legacy.Entities.Weapons
{
    public class FakeWoodenSword : Weapon
    {
        public FakeWoodenSword()
        {

            Name = "Деревянный меч";
            OriginDmg = Damage = 0.1m;
            Description = "Такой палкой разве что крапиву лупить!\\ Однако, этот меч вам что-то напоминает...";
            Special = string.Empty;
            InventoryColor = ConsoleColor.White;

        }
    }
}
