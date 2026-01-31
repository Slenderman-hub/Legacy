using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class ClericStaff : Weapon, IPreSpecial
    {
        private const int undeadStagger = 1;
        private const int heroStagger = 3;
        public ClericStaff() 
        {
            Name = "Церковный скипетр";
            OriginDmg = Damage = 2;
            Description = "Будет служить вам верой и правдой. Странно, что в этом месте, кто-то вообще может верить в благо.";
            Special = $"Наносит [2х] кратный урон по врагам типа [Нежить] и накладывает им [{undeadStagger}] ошеломления. При противниках другого типа, уже вы получаете [{heroStagger}] ошеломления и снимаете столько же с противника";
            InventoryColor = ConsoleColor.Yellow;
        }
        public void PreCast(Hero hero, Enemy enemy)
        {
            if(enemy.Type == "Нежить")
            {
                enemy.Health -= Damage;
                enemy.Stagger += undeadStagger;
            }
            else
            {
                hero.Stagger += heroStagger;
                enemy.Stagger -= heroStagger;
            }


        }
    }
}
