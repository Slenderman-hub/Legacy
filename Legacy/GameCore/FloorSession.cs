
using Legacy.Entities;
using Legacy.Entities.Enemies;

namespace Legacy
{
    public enum Actions
    {
        Up = 1,
        Down,
        Left,
        Right,
        Nothing,
        Swap,
        Inventory,
        Use,
        Exit,
    }
    public class FloorSession
    {
        public static List<Entity> Entities = new List<Entity>();

        public static bool FloorIsRunning = false;

        public static char[,] Map { get; set; }

        public void Start()
        {
            FloorIsRunning = true;

            MapWriter.GenerateMap();
            DrawMap();

            StatUI.DrawStatUI();

            Core.Game.Logger.DrawLoggerUI();

            
            
            
            while (FloorIsRunning)
            {
                if (Core.Game.Hero.Health <= 0)
                {
                    if (ResurrectionCheck())
                        HeroMove();
                    else 
                    {
                        Core.Game.GameIsRunning = false;
                        return;
                        
                    }
                }
                else
                    HeroMove();

                Thread.Sleep(10);
                EnemiesMove();
                StatUI.DrawStatUI();
                

            }
            Core.Progress.Save();

        }

        private bool ResurrectionCheck()
        {
            foreach (var item in Core.Game.Hero.Inventory.Weapons)
                if(item is IResurrection resurrect)
                    if (resurrect.Resurrect(Core.Game.Hero))
                        return true;

            foreach (var item in Core.Game.Hero.Inventory.Items)
                if (item is IResurrection resurrect)
                    if (resurrect.Resurrect(Core.Game.Hero))
                        return true;

            return false;
        }

        private void EnemiesMove()
        {
            for (int i = Entities.Count - 1; i > -1 ; i--)
                if (Entities[i] is Enemy enemy)
                    enemy.Action((Actions)Random.Shared.Next(1, 5));

        }

        public static void HeroMove()
        {
            if (Core.Game.Hero.Health <= 0)
                return;
        
            ConsoleKeyInfo key = default;
            while (Console.KeyAvailable)
                key = Console.ReadKey(true);

            
            var userInput = Console.ReadKey(true).Key;
            switch (userInput)
            {
                case ConsoleKey.W:
                    Core.Game.Hero.Action(Actions.Up);
                    break;
                case ConsoleKey.S:
                    Core.Game.Hero.Action(Actions.Down);
                    break;
                case ConsoleKey.A:
                    Core.Game.Hero.Action(Actions.Left);
                    break;
                case ConsoleKey.D:
                    Core.Game.Hero.Action(Actions.Right);
                    break;
                case ConsoleKey.R:
                    Core.Game.InvInterface.OpenInterface(InventoryInterface.TabTypes.Weapons);
                    goto case ConsoleKey.N;
                case ConsoleKey.Y:
                    Core.Game.InvInterface.OpenInterface(InventoryInterface.TabTypes.Bestiary);
                    goto case ConsoleKey.N;
                case ConsoleKey.T:
                    Core.Game.InvInterface.OpenInterface(InventoryInterface.TabTypes.Items);
                    goto case ConsoleKey.N;
                case ConsoleKey.Spacebar:
                    Core.Game.Hero.Action(Actions.Swap);
                    break;
                case ConsoleKey.E:
                    Core.Game.Hero.Action(Actions.Use);
                    break;
                case ConsoleKey.N:
                    Core.Game.Hero.Action(Actions.Nothing);
                    break;
                default:
                    HeroMove();
                    break;
            }
        }
        public static void DrawMap()
        {
            Console.Clear();
            
            for (int i = 0; i < Map.GetLength(0); i++)
            {
                foreach (var item in Enumerable.Range(0, (int)(Console.WindowWidth / 2.95)))
                    Console.Write(" ");

                for (int j = 0; j < Map.GetLength(1); j++)
                {
                    Console.BackgroundColor = Core.Game.Location.BackGroundColor;

                    if (MapWriter.WallIcons.Contains(Map[i, j]))
                        Console.ForegroundColor = Core.Game.Location.WallColor;
                    else
                    {
                        Entity entity = Entities.FirstOrDefault(e => e.Pos == (j, i));
                        if (entity != null)
                            Console.ForegroundColor = entity.IconColor;
                        else
                            Console.ForegroundColor = ConsoleColor.Cyan;
                    }
                    Console.Write(Map[i, j]);
                    Console.ResetColor();

                }
                Console.WriteLine();
            }
            
        }
        public static void WriteNewPosition(char s, (int x, int y) value, ConsoleColor color = ConsoleColor.White)
        {
            Console.BackgroundColor = Core.Game.Location.BackGroundColor;

            var defaultPos = Console.GetCursorPosition();
            Map[value.y, value.x] = s;
            Console.SetCursorPosition(value.x + Core.Game.CenterIndent, value.y);
            Console.ForegroundColor = color;
            Console.Write(Map[value.y, value.x]);

            Console.SetCursorPosition(defaultPos.Left, defaultPos.Top);
            Console.ResetColor();
        }
        public static void SwapPosition(Entity entity1, Entity entity2)
        {
            var temp = entity1.Pos;
            entity1.Pos = entity2.Pos;
            entity2.Pos = temp;
        }
    }
}
