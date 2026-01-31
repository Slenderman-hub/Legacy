using Legacy.Entities.Weapons;
namespace Legacy.Entities.Enemies
{
    public class DeathSeeker : Enemy
    {
        public int Gold = 0;
        public DeathSeeker()
        {
            Id = 1;
            Icon = '&';
            IconColor = ConsoleColor.Gray;
            Name = "Искатель Смерти";
            Type = "Искатель Смерти";
            OriginHP = Health = 20;
            OriginDmg = Damage = 1;
            Description = "Главная жертва вечности, обречённая на одержимость бесконечными поисками.\\ Казалось бы, родная вам душа... Но вы слишком горды, чтобы водить с кем-либо дружбу. Любая жертва ради цели.";
            Special = $"Сражается с любыми существами и взаимодействует с точками интереса.\\ Подбирая [!], меняет свой урон на значение показателя урона у подобранного оружия.\\ Открывает [#].\\ Заходя в [@], покидает этаж.";

        }
        protected override void HandleNextTile((int x, int y) next)
        {
            switch (FloorSession.Map[next.y, next.x])
            {
                case ' ':
                    base.HandleNextTile(next);
                    break;
                case '@':
                    Death();
                    Core.Game.Logger.Log($"Кто-то покинул этаж.", ConsoleColor.DarkMagenta, true);
                    break;
                case '!':
                    Weapon weapon = (Weapon)FloorSession.Entities.FirstOrDefault(w => w.Pos == next);
                    weapon.Death();
                    Core.Game.Logger.Log($"Кто-то подобрал [{weapon.Name}].", ConsoleColor.DarkMagenta, true);
                    LootWeapons.Add(weapon);
                    IconColor = ConsoleColor.DarkRed;
                    Damage += weapon.Damage;
                    break;
                case '#':
                    Chest chest = (Chest)FloorSession.Entities.FirstOrDefault(w => w.Pos == next);
                    chest.Open(this);
                    break;
                case '&':
                    if (next == Core.Game.Hero.Pos)
                        Attack(Core.Game.Hero);
                    else
                        goto default;
                    break;
                default:
                    if (MapWriter.WallIcons.Contains(FloorSession.Map[next.y, next.x]))
                        break;
                    Entity entity = FloorSession.Entities.FirstOrDefault(e => e.Pos == next);
                    if(entity is Enemy enemy)
                        enemy.Health -= Damage;
                    break;
            }
        }
        public override void DeathByHero()
        {
            base.DeathByHero();
            if(Gold > 0)
            {
                Core.Game.Hero.Gold += Gold;
                Core.Game.Logger.Log($"Вы получили [{Gold}] золота.");
            }
                
        }
    }
}
