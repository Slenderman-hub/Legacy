using Legacy.Entities.Weapons;

namespace Legacy.Entities.Enemies
{
    public class Gluttony : DeathSeeker
    {
        private const decimal bonusHP = 10;
        public Gluttony()
        {
            Id = 3;
            IconColor = ConsoleColor.Yellow;
            Name = "Обжорство";
            Type = "Искатель Смерти";
            OriginHP = Health = 60;
            OriginDmg = Damage = 5;
            Description = "Искателю Смерти в его одержимости поисками, закрыты все пути к удовольствию, кроме одного...\\ Вечные Скитальцы все еще могут набивать себе брюхо, разной пищей, оттого некоторые на этой почве просто сходят с ума. Они жрут, нажираются и жиреют, а им — всё мало. Искатели не хотят даже задумываться о том, чтобы вернуться обратно к поискам. Они хотят забыться и жить лишь своим чревом...";
            Special = $"При убийстве врага пожирает его труп, получая прирост к ОЗ, равный половине максимального здоровья убитого противника.\\ Пожирает сундуки, получая [{bonusHP}] единиц к ОЗ.";

            LootWeapons.Add(new GluttonyGlaive());
        }
        protected override void HandleNextTile((int x, int y) next)
        {
            switch (FloorSession.Map[next.y, next.x])
            {
                case ' ':
                    base.HandleNextTile(next);
                    break;
                case '@':
                    base.HandleNextTile(next);
                    break;
                case '!':
                    base.HandleNextTile(next);
                    break;
                case '#':
                    Chest chest = (Chest)FloorSession.Entities.FirstOrDefault(w => w.Pos == next);
                    chest.Death();
                    Health += bonusHP;
                    Core.Game.Logger.Log("Кто-то набивает свое чрево...", ConsoleColor.DarkMagenta, true);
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
                    if (entity is Enemy enemy)
                    {
                        enemy.Health -= Damage;
                        if (enemy.Health <= 0)
                        {
                            Health += (enemy.OriginHP / 2);
                            Core.Game.Logger.Log("Кто-то набивает свое чрево...", ConsoleColor.DarkMagenta, true);
                        }
                    }
                    break;
            
            }
        }
    }
}
