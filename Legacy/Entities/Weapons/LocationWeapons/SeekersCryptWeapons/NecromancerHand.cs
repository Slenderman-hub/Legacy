using Legacy.Entities.Enemies;
using Legacy.Entities.Items;

namespace Legacy.Entities.Weapons
{
    public class NecromancerHand : Weapon, IPostSpecial
    {
        public NecromancerHand()
        {
            Name = "Длань некроманта";
            OriginDmg = Damage = 3m;
            Description = "Нехитрая перчатка, которую обычно носят ученики некромантов. Из неё слабо изливается аура некротической магии.\\ Каждый в детстве хотел стать некромантом, хотя бы на 5 минут в своих грёзах. Но знаете, сначала копаешь эту могилу – вся рука в мозолях! Потом еще мана закончилась... И этот охранник кладбища как на зло, все не угомонится! Нет уж, лучше дальше лежать на сене.";
            Special = "После убийства врага Дланью, если его тип был [Нежить], то вы получите предмет [Зов Нежити].";
            InventoryColor = ConsoleColor.DarkGreen;
        }

        public void PostCast(Hero hero, Enemy enemy)
        {
            if (enemy.Health <= 0)
                if (enemy.Type == "Нежить")
                    hero.Inventory.Items.Add(new UndeadCall(enemy));
        }

        public class UndeadCall : Item
        {
            private Enemy _enemyData; 
            public UndeadCall(Enemy enemy)
            {
                Name = $"Зов Нежити [{enemy.Name}]";
                Description = $"Только свистни – он появится!";
                Special = "Создает позади вас дружественную нежить (если клетка не занята).";
                InventoryColor = ConsoleColor.Green;

                _enemyData = enemy;
            }
            public virtual void UseOnEnemy(Enemy enemy) { }

            public virtual void UseOnHero(Hero hero)
            {
                Entity entity = FloorSession.Entities.FirstOrDefault(e => e.Pos == hero.LastPos);
                if(entity == null && hero.LastPos != (-1,-1))
                {
                    HumbleUndead humbleUndead = new HumbleUndead(_enemyData);
                    humbleUndead.Spawn(hero.LastPos);
                    FloorSession.WriteNewPosition(humbleUndead.Icon, humbleUndead.Pos, humbleUndead.IconColor);
                }
            }
            public class HumbleUndead : Enemy
            {
                public HumbleUndead(Enemy enemy)
                {
                    Id = 17;
                    Icon = enemy.Icon;
                    IconColor = ConsoleColor.Green;
                    Name = "Скромняга";
                    Type = "Нежить";
                    OriginHP = Health = enemy.OriginHP;
                    OriginDmg = Damage = enemy.OriginDmg;
                    Description = "Как говорится: \"За склеп и двор – кастую в упор.\".\\ Впрочем, он все же скромный парень, хоть и душонка с гнильцой. Однако, всё познаётся в сравнении с вашей...";
                    Special = string.Empty;

                }
                protected override void HandleNextTile((int x, int y) next)
                {
                    switch (FloorSession.Map[next.y, next.x])
                    {
                        case ' ':
                            base.HandleNextTile(next);
                            break;
                        case '&':
                            if (next == Core.Game.Hero.Pos)
                                Core.Game.Logger.Log($"[{Name}] поглядывает на вас...");
                            else
                                goto default;
                            break;
                        default:
                            if (MapWriter.WallIcons.Contains(FloorSession.Map[next.y, next.x]))
                                break;
                            Entity entity = FloorSession.Entities.FirstOrDefault(e => e.Pos == next);
                            if (entity is Enemy enemy)
                                enemy.Health -= Damage;
                            break;
                    }
                }
            }

        }
    }
}
