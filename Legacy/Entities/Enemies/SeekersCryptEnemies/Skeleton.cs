namespace Legacy.Entities.Enemies
{
    public class Skeleton : Enemy
    {
        public Skeleton()
        {
            Id = 9;
            Icon = 'S';
            IconColor = ConsoleColor.White;
            Name = "Скелет";
            Type = "Нежить";
            OriginHP = Health = 5;
            OriginDmg = Damage = 3;
            Description = "Не всякая душа способна вынести вечность. Она искажается, гниёт, изменяется и в конечном итоге превращается в то, что люди обычно зовут \"нежитью\".\\ Впрочем, последствия, которые несет за собой начало эпохи Вечности никогда не смогут отвлечь вас от цели... Ничто не сможет.";
            Special = $"Может поглотить другого скелета и превратиться в костяного голема.";

        }

        protected override void HandleNextTile((int x, int y) next)
        {
            if (FloorSession.Map[next.y, next.x] == 'S')
            {
                Enemy enemy = (Enemy)FloorSession.Entities.FirstOrDefault(s => s.Pos == next);
                if (enemy == null || enemy is not Skeleton)
                    return;
                else
                {
                    enemy.Death();
                    Death();
                    BoneGolem bG = new BoneGolem(Health, Damage);
                    bG.Spawn(Pos);
                    FloorSession.WriteNewPosition(bG.Icon, bG.Pos, bG.IconColor);
                }
            }
            else
            {
                base.HandleNextTile(next);
            }
        }
    }
}
