using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Legacy
{
    public static class StatUI
    {
        public const int HEIGHT = 30;
        public static void DrawStatUI()
        {
            DrawCore();
            DrawStats();
        }

        private static void DrawStats()
        {
            if (Core.Game.Hero.Health >= Core.Game.Hero.MaxHealth / 2)
                Console.ForegroundColor = ConsoleColor.Green;
            else
                Console.ForegroundColor = ConsoleColor.Red;
            DrawStat($"[+]  ОЗ: [{Core.Game.Hero.Health} / {Core.Game.Hero.MaxHealth}]", 2);
            Console.ForegroundColor = ConsoleColor.Yellow;
            DrawStat($"[$]  Золото: [{Core.Game.Hero.Gold}]", 4);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            DrawStat($"[@]  Этаж: [{Core.Game.Location.Level}/{Core.Game.Location.MaxLevel}]", 6);
            Console.ForegroundColor = ConsoleColor.Cyan;
            DrawStat($"[?]  Ошеломление: [{Core.Game.Hero.Stagger}]", 8);
            Console.ForegroundColor = ConsoleColor.Magenta;
            DrawStat($"[!]  Оружие: [{Core.Game.Hero.EquippedWeapon?.Name}]", 10);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            DrawStat($"[№]  Предмет: [{Core.Game.Hero.EquippedItem?.Name ?? "НЕТ"}]", 12);
            Console.ResetColor();

           void DrawStat(string lineUI, int y)
           {
            Console.SetCursorPosition(1, y);
            Console.Write(lineUI.PadRight(Core.Game.CenterIndent - 2 - lineUI.Length));
           }

        }
        


        private static void DrawCore()
        {

            Console.ForegroundColor = Core.Game.Location.UIColor;

            int nameStart = (Core.Game.CenterIndent) / 2 - Core.Game.Location.Name.Length;
            for (int i = 0; i < Core.Game.CenterIndent - 5; i++)
            {
                Console.SetCursorPosition(i, 0);
                if (i == nameStart - 2)
                {
                    Console.Write('┐');
                    Console.SetCursorPosition(i, 1);
                    Console.Write('└');
                    for (int j = 0; j < Core.Game.Location.Name.Length + 2; j++)
                    {
                        i++;
                        Console.Write('─');
                    }
                    
                    Console.Write('┘');
                    i++;
                    Console.SetCursorPosition(i, 0);
                    
                    Console.Write('┌');
                }
                
                if (i == 0)
                    Console.Write("┌");
                if(i == Core.Game.CenterIndent - 6)
                    Console.Write("┐");
                else
                {
                    Console.Write("─");
                }
            }
            for (int i = 0; i < Core.Game.CenterIndent - 5; i++)
            {
                Console.SetCursorPosition(i, HEIGHT);
                if (i == 0)
                    Console.Write("└");
                else if (i == Core.Game.CenterIndent - 6)
                    Console.Write("┘");
                else
                    Console.Write("─");
            }
            
            for (int i = 1; i < HEIGHT; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("│");
                Console.SetCursorPosition(Core.Game.CenterIndent - 6, i);
                Console.Write("│");
            }
            Console.ResetColor();

            string guideBanner = " [?        ?]";
            for (int i = 1; i < Core.Game.CenterIndent - 6; i++)
            {
                Console.SetCursorPosition(i, 16);
                if (i == (Core.Game.CenterIndent / 2 - guideBanner.Length + 2))
                {
                    Console.Write(guideBanner);
                    i += guideBanner.Length;

                }
                else
                {
                    Console.Write('-');
                }
            }
            Console.SetCursorPosition(1, 18);
            Console.Write("* [W/A/S/D] - Перемещение | [Пробел] - Свап");
            Console.SetCursorPosition(1, 20);
            Console.Write("* [R] - Открыть инвентарь");
            Console.SetCursorPosition(1, 22);
            Console.Write("* [E] - Использовать предмет");
            Console.SetCursorPosition(1, 24);
            Console.Write("{ @ } - Проход");
            Console.SetCursorPosition(1, 25);
            Console.Write("{ ! } - Оружие");
            Console.SetCursorPosition(1, 26);
            Console.Write("{ # } - Сундук");
            Console.SetCursorPosition(1, 27);
            Console.Write("{ ? } - Предмет");
            Console.SetCursorPosition(1, 28);
            Console.Write("{ K } - Существо");



            Console.SetCursorPosition(nameStart, 0);
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write(Core.Game.Location.Name.ToUpper());
            Console.ForegroundColor = Core.Game.Location.UIColor;

            Console.ResetColor();
            
        }
    }
}
