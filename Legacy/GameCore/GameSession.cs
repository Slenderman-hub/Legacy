using Legacy.Entities;

namespace Legacy
{
    public class GameSession
    {
        public const int MapWidth = 100; 
        public const int MapHeight = 50;
        public readonly int CenterIndent = (int)(Console.WindowWidth / 2.95);
        public InventoryInterface InvInterface { get; private set; }
        public EventLogger Logger { get; private set; }

        public bool GameIsRunning { get; set; } = false;

        public Hero Hero = new Hero();
        public Location Location = new SeekersCrypt();
        public void Start()
        {
            InvInterface = new InventoryInterface();
            Logger = new EventLogger();
            Console.CursorVisible = false;
            GameIsRunning = true;
            while (GameIsRunning)
            {
                FloorSession  floor = new FloorSession();
                floor.Start();
            }

            StartDeathMonolog();
        }


        public static ConsoleKey UserInput(int milliseconds)
        {
            Thread.Sleep(milliseconds);
            ConsoleKeyInfo key = default;
            while (Console.KeyAvailable)
                key = Console.ReadKey(true);
            return key.Key;
        }
        private void StartDeathMonolog()
        {
            (int x, int y) pos = (Console.WindowWidth / 2, Console.WindowHeight / 2);

            Console.Clear();
            Console.SetCursorPosition(pos.x, pos.y);
            Console.WriteLine("Ха-ха, ловко они тебя, да?");
            Thread.Sleep(3000);

            Console.Clear();
            Console.SetCursorPosition(pos.x, pos.y);
            Console.WriteLine("Ладно извини...");
            Thread.Sleep(3000);
            Console.Clear();
        }




    }
}
