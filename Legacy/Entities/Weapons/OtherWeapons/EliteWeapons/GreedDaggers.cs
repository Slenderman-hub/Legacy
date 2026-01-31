using Legacy.Entities.Enemies;


namespace Legacy.Entities.Weapons
{
    public class GreedDaggers : Weapon, IPostSpecial
    {
        private const int bonusDmg = 1;
        private const decimal bonusGold = 40;
        public GreedDaggers()
        {
            Name = "Кинжалы Жадности";
            OriginDmg = Damage = 1;
            Description = "За такие деньги, можно и мать родную прирезать!\\ Жаль только, что тяжесть греха тянет вас в родное пекло";
            Special = $"За каждый удар по противнику, вы получаете [урон * [{bonusGold}]] золота, а урон кинжалов растет на [{bonusDmg}]. За каждое использование вам наносится повреждение равное [3х] кратному урону оружия.";
            InventoryColor = ConsoleColor.Green;

        }

        public void PostCast(Hero hero, Enemy enemy)
        {
            hero.Gold += (int)(Damage * bonusGold);
            hero.Health -= Damage * 3;
            OriginDmg = Damage += bonusDmg;
            Core.Game.Logger.Log($"Ваша жадность растёт...",ConsoleColor.DarkMagenta);
        }

    }
}
