namespace Legacy.Entities.Enemies
{
    public class CoffinWorm : Enemy
    {
        
        public CoffinWorm()
        {
            Id = 12;
            Icon = 'Ч';
            IconColor = ConsoleColor.Yellow;
            Name = "Гробовой червь";
            Type = "Инсектоид";
            OriginHP = Health = 10;
            OriginDmg = Damage = 3;
            Description = "Кажется, что этот склеп червивый... Получается, он вкусный? В таких вопросах можно смело обращаться к данному червяку. Впрочем, костлявых собеседников он выносит только сквозь призму своего кишечного тракта. ";
            Special = $"Поедая скелетов, жиреет на [{OriginHP}] ОЗ.";
        }
        protected override void HandleNextTile((int x, int y) next)
        {
            if (FloorSession.Map[next.y, next.x] != ' ')
            {
                Entity enemy = FloorSession.Entities.FirstOrDefault(s => s.Pos == next);
                if (enemy == null || enemy is not Skeleton)
                    return;
                else
                {
                    enemy.Death();
                    Health += OriginHP;
                }
            }
            else
            {
                base.HandleNextTile(next);
            }
        }
    }
}
