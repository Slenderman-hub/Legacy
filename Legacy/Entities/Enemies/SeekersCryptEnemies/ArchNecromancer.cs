using Legacy.Entities.Weapons;

namespace Legacy.Entities.Enemies
{
    public class ArchNecromancer : DeathSeeker
    {
        private const int OriginCooldown = 5;

        private int _cooldown = 0;
        public List<Enemy> _minions = new List<Enemy>();
        public ArchNecromancer()
        {
            Id = 14;
            Icon = 'A';
            IconColor = ConsoleColor.Cyan;
            Name = "Архинекромант";
            Type = "Искатель Смерти";
            OriginHP = Health = 100;
            OriginDmg = Damage = 1;
            Description = "Раньше — всеми уважаемый Архиепископ Альтаир. Ныне — скрывающийся в заброшенных склепах Архинекромант.\\ Бывшему любимцу Бога и народа своя же тень теперь к лицу. Сойдя с орбиты веры, он теперь служит лишь крикам ужаса, что так бодрят его дух.";
            Special = $"[Каждый {OriginCooldown} ход]: Призывает проклятого гуля или святого стража. Если призванное существо умирает, он получает повреждение равное базовому здоровью существа.";

        }
        public override void Death()
        {
            base.Death();
            for (int i = _minions.Count - 1; i > -1; i--)
                _minions[i].Death();
            Passage passage = new Passage(new SeekersCrypt(), ConsoleColor.Cyan);
            passage.Spawn(Pos);
            FloorSession.WriteNewPosition(passage.Icon, passage.Pos, ConsoleColor.Cyan);

        }

        protected override void HandleNextTile((int x, int y) next)
        {
            switch (FloorSession.Map[next.y, next.x])
            {
                case ' ':
                    if(_cooldown != 0)
                    {
                        base.HandleNextTile(next);
                        _cooldown--;
                    }
                    else
                    {
                        _cooldown = OriginCooldown;
                        Enemy enemy = new Enemy();
                        switch (Random.Shared.Next(0, 3))
                        {
                            case 0:
                                enemy = new HolyGuardian(this);
                                break;
                            case > 0:
                                enemy = new CursedGhoul(this);
                                break;
                                
                        }
                        enemy.Spawn(next);
                        _minions.Add(enemy);
                        FloorSession.WriteNewPosition(enemy.Icon, enemy.Pos, enemy.IconColor);
                    }
                    break;
                case '@':
                    break;
                case '&':
                    if (next == Core.Game.Hero.Pos)
                    {
                        Entity entity = FloorSession.Entities.FirstOrDefault(e => e.Pos == Core.Game.Hero.LastPos);
                        if (entity is null)
                        {
                            HolyGuardian holyGuardian = new HolyGuardian(this);
                            holyGuardian.Spawn(Core.Game.Hero.LastPos);
                            FloorSession.WriteNewPosition(holyGuardian.Icon, holyGuardian.Pos, holyGuardian.IconColor);
                            break;
                        }
                        else
                            break;
                    }
                    else
                        break;
                default:
                    base.HandleNextTile(next);
                    break;
            }
        }


        public class CursedGhoul : Ghoul
        {
            private ArchNecromancer _creator = new ArchNecromancer(); 
            public CursedGhoul(ArchNecromancer creator)
            {
                Id = 15;
                IconColor = ConsoleColor.DarkGreen;
                Name = "Проклятый гуль";
                OriginHP = Health = 10;
                Description = "Ранее мерзкое, теперь еще и жалкое создание. Стать чужой марионеткой никому не пожелаешь, а марионеткой Архинекроманта так тем-более.";

                _creator = creator;
            }
            public override void Death()
            {
                base.Death();
                _creator.Health -= OriginHP;
                if (_creator._minions.Contains(this))
                    _creator._minions.Remove(this);
            }
        }
        public class HolyGuardian : Enemy
        {
            private ArchNecromancer _creator = new ArchNecromancer();
            public HolyGuardian(ArchNecromancer creator)
            {
                Id = 16;
                Icon = 'F';
                IconColor = ConsoleColor.Yellow;
                Name = "Святой страж";
                Type = "Голем";
                OriginHP = Health = 30;
                OriginDmg = Damage = 15;
                Description = "Слепая вера это прямая дорожка в могилу. Впрочем, на счастье Альтаира, могилы – прямая дорога к пополнению его кукольного состава";
                Special = $"Не передвигается.\\ Атакует любое существо, кроме союзников.\\ Каждый раз, нанося урон, страж теряет [{Damage}] ОЗ.";

                _creator = creator;
            }

            protected override void HandleNextTile((int x, int y) next)
            {
                switch (FloorSession.Map[next.y, next.x])
                {
                    case ' ':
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
                        if (entity is Enemy enemy && entity is not ArchNecromancer && entity is not CursedGhoul && entity is not HolyGuardian)
                        {
                            enemy.Health -= Damage;
                            Health -= Damage;
                        }
                        break;
                }
            }

            public override void Attack(Hero hero)
            {
                base.Attack(hero);
                Health -= Damage;
            }

            public override void Death()
            {
                base.Death();
                _creator.Health -= OriginHP;
                if(_creator._minions.Contains(this))
                    _creator._minions.Remove(this);
            }
        }
        
    }
}
