using Legacy.Entities.Items;
using Legacy.Entities.Weapons;
using System.Text.Json.Serialization;

namespace Legacy.Entities.Enemies
{
    public class Enemy : Entity
    {
        [JsonInclude]
        public int Id = 0;
        [JsonInclude]
        public string Name = string.Empty;
        [JsonInclude]
        public decimal OriginHP = 1;
        [JsonInclude]
        public decimal OriginDmg = 1;
        [JsonInclude]
        public string Description = string.Empty;
        [JsonInclude]
        public string Type = string.Empty;
        [JsonInclude]
        public string Special = string.Empty;

        public decimal Health = 1;
        public decimal Damage = 1;
        public (int x, int y) LastPos = (-1,-1);



        public List<Item> LootItems = new List<Item>(0);
        public List<Weapon> LootWeapons = new List<Weapon>(0);


        public (int x, int y) LastHeroPos = (-1,-1);

        private int StaggerImmune = 0;
        public int Stagger = 0;

        [JsonConstructor]
        public Enemy() { }
        public virtual void Action(Actions action)
        {
            if(Health <= 0)
            {
                Death();
                return;
            }

            (bool,Actions) HeroNearby = CheckForHeroNearby();
            (bool, Actions) HeroMaybeNearby = CheckForLastHeroPos();

            if (HeroNearby.Item1)
                action = HeroNearby.Item2;
            else if(HeroMaybeNearby.Item1)
                action = HeroMaybeNearby.Item2;



            if (Stagger > 0)
            {
                StaggerImmune++;
                Stagger -= StaggerImmune;
                return;
            }
            else
                if (StaggerImmune > 0)
                    StaggerImmune--;
            if (Stagger < 0)
                Stagger++;


                switch (action)
                {
                    case Actions.Up:
                        if (Pos.y - 1 >= 1)
                            HandleNextTile((Pos.x, Pos.y - 1));
                        break;
                    case Actions.Down:
                        if (Pos.y + 1 < GameSession.MapHeight - 1)
                            HandleNextTile((Pos.x, Pos.y + 1));
                        break;
                    case Actions.Left:
                        if (Pos.x - 1 >= 1)
                            HandleNextTile((Pos.x - 1, Pos.y));
                        break;
                    case Actions.Right:
                        if (Pos.x + 1 < GameSession.MapWidth)
                            HandleNextTile((Pos.x + 1, Pos.y));
                        break;
                    case Actions.Nothing:
                        break;
                    default:
                        break;
                }
        }

        protected (bool, Actions) CheckForLastHeroPos()
        {
            if (LastHeroPos == (-1, -1))
                return (false, Actions.Nothing);
            (bool, Actions) result = (false,Actions.Nothing);

            if (LastHeroPos == (Pos.x + 1, Pos.y))
                result =(true, Actions.Right);
            else if (LastHeroPos == (Pos.x - 1, Pos.y))
                result = (true, Actions.Left);
            else if (LastHeroPos == (Pos.x, Pos.y+ 1))
                result = (true, Actions.Down);
            else if (LastHeroPos == (Pos.x, Pos.y - 1))
                result = (true, Actions.Up);

            LastHeroPos = (-1, -1);
            return result;
        }

        protected (bool, Actions) CheckForHeroNearby()
        {
            if (Core.Game.Hero.Pos == (Pos.x + 1, Pos.y))
            {
                LastHeroPos = Core.Game.Hero.Pos;
                return (true, Actions.Right);
            }
            if(Core.Game.Hero.Pos == (Pos.x - 1, Pos.y))
            {
                LastHeroPos = Core.Game.Hero.Pos;
                return (true, Actions.Left);
            }
            if (Core.Game.Hero.Pos == (Pos.x, Pos.y+ 1))
            {
                LastHeroPos = Core.Game.Hero.Pos;
                return (true, Actions.Down);
            }
            if (Core.Game.Hero.Pos == (Pos.x, Pos.y -1))
            {
                LastHeroPos = Core.Game.Hero.Pos;
                return (true, Actions.Up);
            }



            return (false, Actions.Nothing);
        }

        protected virtual void HandleNextTile((int x, int y) next)
        {
            
            switch (FloorSession.Map[next.y, next.x])
            {
                case ' ':
                    FloorSession.WriteNewPosition(' ', Pos);
                    LastPos = Pos;
                    Pos = next;
                    FloorSession.WriteNewPosition(Icon, Pos, IconColor);
                    break;
                case '|':
                    break;
                case '&':
                    if(next == Core.Game.Hero.Pos)
                        Attack(Core.Game.Hero);
                    else
                        goto default;
                    break;
                default:
                    break;
            }
        }

        public virtual void Attack(Hero hero)
        {
            hero.Health -= Damage;
            SoundPlayer.Play("Hurt.mp3");
            Core.Game.Logger.Log($"[{Name}] наносит вам [{Damage}] урона",ConsoleColor.Red);
        }

        public virtual void DeathByHero()
        {
            base.Death();
            SoundPlayer.Play("EnemyDeath.mp3");
            foreach (Item item in LootItems)
            {
                Core.Game.Hero.Inventory.Items.Add(item);
                Core.Game.Logger.Log($"Вы получили предмет [{item.Name}]", ConsoleColor.DarkYellow);
            }
            foreach (Weapon item in LootWeapons)
            {
                Core.Game.Hero.Inventory.Weapons.Add(item);
                Core.Game.Logger.Log($"Вы получили оружие [{item.Name}]", ConsoleColor.Magenta);
            }
        }
        public virtual void RecordToBestiary()
        {
            Enemy dto =  new Enemy()
            {
                Id = Id,
                Name = Name,
                Icon = Icon,
                Description = Description,
                Special = Special,
                OriginDmg = OriginDmg,
                OriginHP = OriginHP,
                Type = Type,
                IconColor = IconColor
            };
            Core.Progress.Bestiary.TryAddToBestiary(dto);
        }
    }
    
}
