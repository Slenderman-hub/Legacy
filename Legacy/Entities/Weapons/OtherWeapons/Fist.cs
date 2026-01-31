using Legacy.Entities.Enemies;

namespace Legacy.Entities.Weapons
{
    public class Fist : Weapon , IPostSpecial, IPreSpecial
    {
        private const int stagger = 1; 
        public Fist() 
        {
            Name = "Кулак";
            OriginDmg = Damage = 1;
            Description = "Ваши руки убили больше, чем дьявол совершил сделок...";
            Special = $"После убийства противника, восстанавливает вам ОЗ в соответствии со значением урона.\\ При ударе накладывает дополнительно [{stagger}] единиц оглушения противнику.";

        }
        public void PreCast(Hero hero, Enemy enemy)
        {
            enemy.Stagger += stagger;
        }

        public virtual void PostCast(Hero hero, Enemy enemy)
        {
            if (enemy.Health <= 0)
                hero.Heal(Damage);
        }

    }
}
