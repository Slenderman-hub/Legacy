using Legacy;

class Core
{
    public static Data Progress = new Data();
    public static GameSession Game = new GameSession();
    static void Main()
    {
        
        Window.SetParameters();
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            (int x, int y) pos = (Console.WindowWidth / 2, Console.WindowHeight / 2);
            Console.WriteLine("[ LEGACY ] v0.1");
            string msg = "Нажмите любую кнопку чтобы начать..";
            Console.SetCursorPosition((pos.x / 2) + msg.Length , pos.y);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(msg);
            Console.ResetColor();
        s:
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.D1:
                    goto s;
                    break;
                case ConsoleKey.D2:
                    goto s;
                    break;
                case ConsoleKey.D3:
                    goto s;
                    break;
                case ConsoleKey.D4:
                    goto s;
                    break;
                default:
                    Game = new GameSession();
                    Game.Start();
                    break;
            }
        }
    }
}

    



    
