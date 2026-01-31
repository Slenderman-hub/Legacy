using Legacy.Entities.Enemies;
using Legacy.Entities.Items;
using Legacy.Entities.Weapons;
using static System.Net.Mime.MediaTypeNames;

namespace Legacy.Entities
{
    public class Hero : Entity
    {
        public int Gold { get; set; } = 0;
        public Inventory Inventory = new Inventory();
        public Weapon EquippedWeapon;
        public Item EquippedItem = null;



        public (int x, int y) LastPos = (-1, -1);
        public int Stagger = 0;
        public int StaggerImmune = 0;

        public decimal Health { get; set; } = 10;
        public decimal MaxHealth = 10;
        public Hero()
        {
            Icon = '&';
            IconColor = ConsoleColor.Cyan;
            Inventory.Weapons.Add(new Fist());
            Inventory.Items.Add(new HealingPotion());
            EquippedWeapon = Inventory.Weapons.First();

        }
        public void Action(Actions action)
        {
            for (int i = Inventory.Weapons.Count - 1; i > -1; i--)
                if (Inventory.Weapons[i] is IPassiveSpecial passiveCast)
                    passiveCast.PassiveCast(this);

            if (Health <= 0)
                return;

            if (Stagger > 0)
            {
                StaggerImmune++;
                Stagger -= StaggerImmune;
                SoundPlayer.Play("Stagger2.mp3");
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
                        if (Pos.y - 1 >= 0)
                            HandleNextTile((Pos.x, Pos.y - 1));
                        break;
                    case Actions.Down:
                        if (Pos.y + 1 < GameSession.MapHeight - 1)
                            HandleNextTile((Pos.x, Pos.y + 1));
                        break;
                    case Actions.Left:
                        if (Pos.x - 1 >= 0)
                            HandleNextTile((Pos.x - 1, Pos.y));
                        break;
                    case Actions.Right:
                        if (Pos.x + 1 < GameSession.MapWidth)
                            HandleNextTile((Pos.x + 1, Pos.y));
                        break;
                    case Actions.Swap:
                        SwapNextTile();
                        break;
                    case Actions.Use:
                        ManageItem();
                        break;
                    case Actions.Nothing:
                        goto default;
                    default:
                        break;
                }
        }

        private void ManageItem()
        {
            if (EquippedItem is null)
                return;

            Stagger += 1;
            FloorSession.WriteNewPosition(Icon, Pos, ConsoleColor.DarkYellow);
            (int x, int y) next = GetNextTile();
            Entity nextEntity = FloorSession.Entities.FirstOrDefault(e => e.Pos == next);

            if (nextEntity == null || nextEntity is not Enemy)
                EquippedItem.UseOnHero(this);

            if(nextEntity is Enemy enemy)
            {
                enemy.RecordToBestiary();
                EquippedItem.UseOnEnemy(enemy);
            }
            FloorSession.WriteNewPosition(Icon, Pos, IconColor);

        }

        private void SwapNextTile()
        {
            FloorSession.WriteNewPosition(Icon, Pos, ConsoleColor.DarkMagenta);
            (int x, int y) next = GetNextTile();
            Entity nextEntity = FloorSession.Entities.FirstOrDefault(e => e.Pos == next);
            if (nextEntity is null)
            {
                FloorSession.WriteNewPosition(Icon, Pos, IconColor);
                return;

            }
            if(nextEntity is Enemy enemy)
                enemy.RecordToBestiary();

            FloorSession.SwapPosition(nextEntity, this);
            FloorSession.WriteNewPosition(Icon, Pos, IconColor);
            FloorSession.WriteNewPosition(nextEntity.Icon, nextEntity.Pos, nextEntity.IconColor);
            LastPos = nextEntity.Pos;
            SoundPlayer.Play("Swap.mp3");


        }

        private (int x, int y) GetNextTile()
        {

            var userInput = Console.ReadKey(true).Key;
            switch (userInput)
            {
                case ConsoleKey.W:
                    if(Pos.y - 1 >= 0)
                        return (Pos.x, Pos.y - 1);
                    break;
                case ConsoleKey.S:
                    if(Pos.y + 1 < GameSession.MapHeight - 1)
                        return (Pos.x, Pos.y + 1);
                    break;
                case ConsoleKey.A:
                    if (Pos.x - 1 >= 0)
                        return (Pos.x - 1, Pos.y);
                    break;
                case ConsoleKey.D:
                    if(Pos.x + 1 < GameSession.MapWidth)
                        return (Pos.x + 1, Pos.y);
                    break;
                default:
                    return GetNextTile();
                
            }
            return (0, 0);
        }


        private void HandleNextTile((int x, int y) next)
        {
            char nextTile = FloorSession.Map[next.y, next.x];
            switch (nextTile)
            {
                case ' ':
                    FloorSession.WriteNewPosition(' ', Pos);
                    LastPos = Pos;
                    Pos = next;
                    FloorSession.WriteNewPosition(Icon, Pos, IconColor);
                    break;
                case '!':
                    Weapon weapon = (Weapon)FloorSession.Entities.FirstOrDefault(w => w.Pos == next);
                    weapon.HeroPickUp();
                    break;
                case '?':
                    Item item = (Item)FloorSession.Entities.FirstOrDefault(w => w.Pos == next);
                    item.HeroPickUp();
                    break;
                case '#':
                    Chest chest = (Chest)FloorSession.Entities.FirstOrDefault(c => c.Pos == next);
                    chest.Open(this);
                    break;
                case '@':
                    Passage portal = (Passage)FloorSession.Entities.FirstOrDefault(p => p.Pos == next);
                    portal.Go();
                    break;
                default:
                    if (MapWriter.WallIcons.Contains(nextTile))
                    {
                        SoundPlayer.Play("Nope.mp3");
                        break;
                    }
                    Enemy enemy = (Enemy)FloorSession.Entities.FirstOrDefault(e => e.Pos == next);
                    Attack(enemy);
                    enemy.RecordToBestiary();
                    break;
            }
        }

        private void Attack(Enemy enemy)
        {
            if (EquippedWeapon is IPreSpecial preCast)
                preCast.PreCast(this, enemy);
            enemy.Health -= EquippedWeapon.Damage;

            SoundPlayer.Play("Attack.mp3");
            Core.Game.Logger.Log($"Вы атакуете [{enemy.Name}], нанося [{EquippedWeapon.Damage}] урона.");
            enemy.Stagger += 2;
            if (enemy.Health <= 0)
                enemy.DeathByHero();
            if (EquippedWeapon is IPostSpecial postCast)
                postCast.PostCast(this, enemy);

        }
        public void Heal(decimal health)
        {
            Health += health;
            if (MaxHealth < Health)
                Health = MaxHealth;
        }
    }
}
