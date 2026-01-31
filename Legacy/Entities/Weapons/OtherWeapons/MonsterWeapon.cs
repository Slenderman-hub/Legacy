using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class MonsterWeapon : Weapon , IPreSpecial
    {
        public MonsterWeapon(decimal damage) 
        {
            Name = "Чудовищное оружие";
            OriginDmg = Damage = damage != 0 ? damage / 2 : 1;
            Description = "Вам настолько понравилось оружие противника, что вы решили его прихватить? Похвально и смекалисто!";
            Special = string.Empty;
            InventoryColor = ConsoleColor.DarkGreen;
        }

        public void PreCast(Hero hero, Enemy enemy)
        {
            //TODO 
        }
    }
}
