using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class TwinBlade : Weapon, IPreSpecial
    {
        private int _hit = 0;
        public TwinBlade()
        {
            Name = "Парный клинок";
            OriginDmg = Damage = 2;
            Description = "Всякой твари по паре. Правда, не в вашем случае...";
            Special = $"Каждый второй удар наносит [1.5х] кратный урон.";
            InventoryColor = ConsoleColor.Cyan;
        }

        public void PreCast(Hero hero, Enemy enemy)
        {
            if (_hit == 1)
            {
                Damage = OriginDmg * 1.5m;
                _hit = 0;
            }
            else
                _hit = 1;
        }
        public void PostCast(Hero hero, Enemy enemy)
        {
            Damage = OriginDmg;
        }
    }
}
