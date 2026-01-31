using Legacy.Entities;
using Legacy.Entities.Enemies;
using Legacy.Entities.Weapons;

namespace Legacy.LocationGens
{
    public abstract class Gen
    {
        protected List<(int x, int y)> FreeCells = new List<(int x, int y)>();
        public void GenerateLocation()
        {
            FloorSession.Entities = new List<Entity>();
            GenerateCore();
            GeneratePattern();
            WallFix();
            GeneratePassage();
            GenerateEnemies();
            GenerateWeapons();
            GenerateСhests();


        }


        protected virtual void GenerateCore()
        {
            Stack<(int x, int y)> stack = new Stack<(int x, int y)>();
            FloorSession.Map[Core.Game.Location.HeroStartPos.y, Core.Game.Location.HeroStartPos.x] = '&';
            Core.Game.Hero.Pos = Core.Game.Location.HeroStartPos;
            stack.Push(Core.Game.Location.HeroStartPos);

            var DeadEnds = new HashSet<(int x, int y)>();
            while (stack.Count > 0)
            {
                var current = stack.Pop();
                var neighbors = GetUnvisitedNeighbors(current.x, current.y);

                if (neighbors.Count > 0)
                {
                    stack.Push(current);
                    var next = neighbors[Random.Shared.Next(neighbors.Count)];

                    int wallX = (current.x + next.x) / 2;
                    int wallY = (current.y + next.y) / 2;

                    FloorSession.Map[wallY, wallX] = ' ';


                    FloorSession.Map[next.y, next.x] = ' ';


                    stack.Push(next);
                }
                else
                {
                    DeadEnds.Add((current.x, current.y));
                }
            }
            FreeCells = DeadEnds.ToList();
            FreeCells.Remove(Core.Game.Location.HeroStartPos);

        List<(int x, int y)> GetUnvisitedNeighbors(int x, int y)
        {
            List<(int x, int y)> neighbors = new List<(int x, int y)>();
            if (x - 2 >= 1 && FloorSession.Map[y, x - 2] == '|')
                neighbors.Add((x - 2, y));
            if (x + 2 < GameSession.MapWidth - 1 && FloorSession.Map[y, x + 2] == '|')
                neighbors.Add((x + 2, y));
            if (y - 2 >= 1 && FloorSession.Map[y - 2, x] == '|')
                neighbors.Add((x, y - 2));
            if (y + 2 < GameSession.MapHeight - 1 && FloorSession.Map[y + 2, x] == '|')
                neighbors.Add((x, y + 2));

            return neighbors;
        }
    }
        protected abstract void GeneratePattern();
        public static void WallFix()
        {
            for (int y = 0; y < GameSession.MapHeight; y++)
            {
                for (int x = 0; x < GameSession.MapWidth; x++)
                {
                    char wall = '|';
                    if (x == 0)
                        FloorSession.Map[y, x] = wall;
                    if (y == 0)
                        FloorSession.Map[y, x] = wall;
                    if (x == GameSession.MapWidth - 1)
                        FloorSession.Map[y, x] = wall;
                    if (y == GameSession.MapHeight - 1)
                        FloorSession.Map[y, x] = wall;

                }
            }
            for (int i = 0; i < GameSession.MapHeight; i++)
            {
                for (int j = 0; j < GameSession.MapWidth; j++)
                {
                    if (FloorSession.Map[i, j] == '|')
                    {
                        bool top = i > 0 && FloorSession.Map[i - 1, j] != ' ';
                        bool bottom = i < GameSession.MapHeight - 1 && FloorSession.Map[i + 1, j] != ' ';
                        bool left = j > 0 && FloorSession.Map[i, j - 1] != ' ';
                        bool right = j < GameSession.MapWidth - 1 && FloorSession.Map[i, j + 1] != ' ';

                        FloorSession.Map[i, j] = GetWallChar(top, bottom, left, right);
                    }
                    else
                        FloorSession.Map[i, j] = FloorSession.Map[i, j];
                }
            }
            char GetWallChar(bool top, bool bottom, bool left, bool right) // Позор
            {
                if (top && bottom && !left && !right) 
                    return '│';
                if (!top && !bottom && left && right) 
                    return '─';
                if (top && right && !bottom && !left) 
                    return '└';
                if (top && left && !bottom && !right) 
                    return '┘';
                if (bottom && right && !top && !left) 
                    return '┌';
                if (bottom && left && !top && !right)
                    return '┐';
                if (top && bottom && right && !left) 
                    return '├';
                if (top && bottom && left && !right) 
                    return '┤';
                if (bottom && left && right && !top) 
                    return '┬';
                if (top && left && right && !bottom) 
                    return '┴';
                if (top && bottom && left && right) 
                    return '┼';
                if (top && !bottom && !left && !right) 
                    return '┴';
                if (bottom && !top && !left && !right) 
                    return '┬';
                if (left && !right && !top && !bottom) 
                    return '┤';
                if (right && !left && !top && !bottom) 
                    return '├';

                return '|';

            }
        }
        protected virtual void GeneratePassage()
        {
            if (Core.Game.Location.Level != Core.Game.Location.MaxLevel)
            {
                (int x, int y) spawn = FreeCells[Random.Shared.Next(FreeCells.Count)];
                FreeCells.Remove(spawn);
                Passage p = new Passage();
                p.Spawn(spawn);
            }
                
        }
        protected abstract void GenerateEnemies();

        protected abstract void GenerateWeapons();
        protected virtual void GenerateСhests()
        {
            if (Core.Game.Location.Level != Core.Game.Location.MaxLevel)
            {
                for (int i = 0; i < GameSession.MapHeight; i++)
                {
                    var spawn = FreeCells[Random.Shared.Next(FreeCells.Count)];
                    FreeCells.Remove(spawn);
                    Chest chest = new Chest();
                    chest.Spawn(spawn);
                }
            }
        }
        protected abstract void SpawnBoss();
        protected void SpawnEliteEnemy()
        {
            var spawn = FreeCells[Random.Shared.Next(FreeCells.Count)];
            FreeCells.Remove(spawn);
            Enemy enemy = new Enemy();
            switch (Random.Shared.Next(0,6))
            {
                case 0:
                    enemy = new Envy();
                    break;
                case 1:
                    enemy = new Gluttony();
                    break;
                case 2:
                    enemy = new Greed();
                    break;
                case 3:
                    enemy = new Grief();
                    break;
                case 4:
                    enemy = new Sloth();
                    break;
                case 5:
                    enemy = new Wrath();
                    break;
            }
            enemy.Spawn(spawn);

        }
        protected void SpawnTierWeapon(int tier)
        {
            var spawn = FreeCells[Random.Shared.Next(FreeCells.Count)];
            FreeCells.Remove(spawn);
            Weapon weapon = new Weapon();
            if (tier == 1)
            {
                switch (Random.Shared.Next(0,10))
                {
                    case 0:
                        weapon = new Claymore();
                        break;
                    case 1:
                        weapon = new ClericStaff();
                        break;
                    case 2:
                        weapon = new DeathScythe();
                        break;
                    case 3:
                        weapon = new FakeWoodenSword();
                        break;
                    case 4:
                        weapon = new Glaive();
                        break;
                    case 5:
                        weapon = new HeroSword();
                        break;
                    case 6:
                        weapon = new Katana();
                        break;
                    case 7:
                        weapon = new Oathblade();
                        break;
                    case 8:
                        weapon = new Thunderbird();
                        break;
                    case 9:
                        weapon = new TwinBlade();
                        break;

                }
            }
            weapon.Spawn(spawn);




        }
        
    }
    
    
}
