using Legacy.Entities.Enemies;
using Legacy.Entities.Items;
using Legacy.Entities.Weapons;

namespace Legacy
{

    public class InventoryInterface
    {
        private readonly int _width = Console.WindowWidth - (Console.WindowWidth / 9);
        private readonly int _height = Console.WindowHeight - (Console.WindowHeight / 4);

        private readonly List<Weapon> _weapons = Core.Game.Hero.Inventory.Weapons;
        private readonly List<Item> _items = Core.Game.Hero.Inventory.Items;
        private List<Enemy> _bestiary = new List<Enemy>();

        private int _selectedIndex = 0;
        private int _scrollOffset = 0;
        private int _itemsPerPage = 0;
        public enum TabTypes
        {
            Weapons,
            Items,
            Bestiary,
            Save
            
        }
        private TabTypes TabType;
        public void OpenInterface(TabTypes tabType)
        {
            TabType = tabType;
            _itemsPerPage = _height / 3;
            _bestiary = Core.Progress.Bestiary.Get();


            switch (TabType)
            {
                case TabTypes.Weapons:
                    Open(DrawWeapons);
                    break;
                case TabTypes.Items:
                    Open(DrawItems);
                    break;
                case TabTypes.Bestiary:
                    Open(DrawBestiary);
                    break;
                case TabTypes.Save:
                    //TODO SaveGame()
                    break;
            }
            SoundPlayer.Play("Open.mp3");
            FloorSession.DrawMap();
            Core.Game.Logger.DrawLoggerUI();

        }
        private void Open(Action drawSomething)
        {
            SoundPlayer.Play("Open.mp3");
            Console.Clear();
            DrawCore();
            DrawTabs();
            _selectedIndex = 0;
            _scrollOffset = 0;
            drawSomething();
            while (true)
            {
                switch (GameSession.UserInput(10))
                {
                    case ConsoleKey.Escape:
                        return;
                    case ConsoleKey.Y:
                        TabType = TabTypes.Bestiary;
                        Open(DrawBestiary);
                        return;
                    case ConsoleKey.T:
                        TabType = TabTypes.Items;
                        Open(DrawItems);
                        return;
                    case ConsoleKey.R:
                        TabType = TabTypes.Weapons;
                        Open(DrawWeapons);
                        return;
                    case ConsoleKey.L:
                        //Save();
                        return;
                    case ConsoleKey.W:
                        if (_selectedIndex > 0)
                        {
                            _selectedIndex--;
                            if (_selectedIndex < _scrollOffset)
                                _scrollOffset = _selectedIndex;
                            SoundPlayer.Play("Switch3.mp3");
                            drawSomething();
                        }
                        break;
                    case ConsoleKey.S:
                        int count = 0;
                        if (TabType == TabTypes.Weapons)
                            count = _weapons.Count - 1;
                        if (TabType == TabTypes.Items)
                            count = _items.Count - 1;                        
                        if (TabType == TabTypes.Bestiary)
                            count = _bestiary.Count - 1;

                        if (_selectedIndex < count)
                            {
                                _selectedIndex++;
                                if (_selectedIndex >= _scrollOffset + _itemsPerPage)
                                    _scrollOffset = _selectedIndex - _itemsPerPage + 1;
                            SoundPlayer.Play("Switch3.mp3");
                            drawSomething();
                            }

                        break;
                    case ConsoleKey.Enter:
                        if(TabType == TabTypes.Weapons)
                        {
                            Core.Game.Hero.EquippedWeapon = _weapons[_selectedIndex];
                            SoundPlayer.Play("Select.mp3");
                        }
                        if (TabType == TabTypes.Items)
                        {

                            Core.Game.Hero.EquippedItem = _items[_selectedIndex];
                            SoundPlayer.Play("Select.mp3");
                        }
                        drawSomething();
                        break;


                }
            }
        }

        private void DrawBestiary()
        {
            TabType = TabTypes.Bestiary;
            int highlightWidth = _width / 2 - 2;

            
            for (int i = 0; i < _itemsPerPage; i++)
            {
                int enemyIndex = _scrollOffset + i;
                int cursorY = (i + 5) + i;

                Console.SetCursorPosition(1, cursorY);

                if (enemyIndex < _bestiary.Count)
                {
                    Enemy enemy = _bestiary[enemyIndex];

                    if (enemyIndex == _selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.Yellow;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                    {
                        Console.ResetColor();
                        Console.ForegroundColor = enemy.IconColor;
                    }

                    string enemyText = $"[{enemy.Icon}] {enemy.Name}";


                    if (enemyText.Length > highlightWidth)
                        enemyText = enemyText.Substring(0, highlightWidth);


                    Console.Write(enemyText);


                    if (enemyText.Length < highlightWidth)
                        Console.Write(new string(' ', highlightWidth - enemyText.Length));

                    Console.ResetColor();
                }
                else
                    Console.Write(new string(' ', highlightWidth));
            }

            if (_selectedIndex >= 0 && _selectedIndex < _bestiary.Count)
            {
                int rightPanelStartX = _width / 2 + 3;
                int rightPanelWidth = _width / 2 - 5;

                for (int row = _height / 12; row < _height / 6; row++)
                {
                    Console.SetCursorPosition(rightPanelStartX, row);
                    Console.Write(new string(' ', rightPanelWidth));
                }
                for (int row = _height / 6 + 1; row < _height - 3; row++)
                {
                    Console.SetCursorPosition(rightPanelStartX, row);
                    Console.Write(new string(' ', rightPanelWidth));
                }

                
                string name = _bestiary[_selectedIndex].Name.ToUpper();
                int nameX = rightPanelStartX + (rightPanelWidth - name.Length) / 2;
                Console.SetCursorPosition(nameX, (_height / 6 - _height / 12));
                Console.ForegroundColor = _bestiary[_selectedIndex].IconColor;
                Console.Write(name);

                int hpY = _height / 6 + 4;
                Console.SetCursorPosition(rightPanelStartX, hpY);
                Console.ForegroundColor = ConsoleColor.Cyan;
                string hPText = _bestiary[_selectedIndex] is Unknown ? $"{{+}} ОЗ: [?]" : $"{{+}} ОЗ: [{_bestiary[_selectedIndex].OriginHP}]";
                Console.Write(hPText);

                Console.SetCursorPosition(rightPanelStartX, hpY + 2);
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                string dmgText = _bestiary[_selectedIndex] is Unknown ? $"{{!}} Урон: [?]" : $"{{!}} Урон: [{_bestiary[_selectedIndex].OriginDmg}]";
                Console.Write(dmgText);

                Console.SetCursorPosition(rightPanelStartX, hpY + 4);
                Console.ForegroundColor = ConsoleColor.Blue;
                string typeText = $"{{?}} Тип: [{_bestiary[_selectedIndex].Type}]";
                Console.Write(typeText);

                int descY = hpY + 8;
                Console.SetCursorPosition(rightPanelStartX, descY);
                Console.ForegroundColor = ConsoleColor.Yellow;
                string descr = $"[┼] {_bestiary[_selectedIndex].Description}";
                List<string> descrLines = SplitMessage(descr, rightPanelWidth);
                for (int j = 0; j < descrLines.Count; j++)
                {
                    Console.Write(descrLines[j]);
                    Console.SetCursorPosition(rightPanelStartX, ++descY);
                }

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                int specialY = descY + 2;
                Console.SetCursorPosition(rightPanelStartX, specialY);
                string special = _bestiary[_selectedIndex] is Unknown ? $"{{!}} Продолжайте исследовать." : $"{{!}} {_bestiary[_selectedIndex].Special}";
                List<string> specialLines = SplitMessage(special, rightPanelWidth);
                for (int j = 0; j < specialLines.Count; j++)
                {
                    Console.Write(specialLines[j]);
                    Console.SetCursorPosition(rightPanelStartX, ++specialY);
                }

            }

            Console.ResetColor();
            Console.SetCursorPosition(3, _height - 3);
            int curr = _bestiary.Count > 0 ? _selectedIndex + 1 : 0;
            Console.Write($"[{curr}/{_bestiary.Count}] │ [W/S] - Листать Вверх/Вниз │ [Enter] - Экипировать");
        }
        private void DrawItems()
        {
            TabType = TabTypes.Items;
            int highlightWidth = _width / 2 - 2; 

            
            for (int i = 0; i < _itemsPerPage; i++)
            {
                int itemIndex = _scrollOffset + i;
                int cursorY = (i + 5) + i;

                Console.SetCursorPosition(1, cursorY);

                if (itemIndex < _items.Count)
                {
                    
                    if (itemIndex == _selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.Yellow;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                        Console.ResetColor();

                    Item item = _items[itemIndex];
                    string mark = Core.Game.Hero.EquippedItem == item ? "(X)" : "( )";
                    string itemText = $"{mark} {item.Name}";

                    
                    if (itemText.Length > highlightWidth)
                        itemText = itemText.Substring(0, highlightWidth);


                    for (int k = 0; k < itemText.Length; k++)
                    {
                        if (itemIndex != _selectedIndex)
                        {
                            if (k < 3)
                                Console.ForegroundColor = ConsoleColor.White;
                            else
                                Console.ForegroundColor = item.InventoryColor;
                        }
                        Console.Write(itemText[k]);
                    }


                    if (itemText.Length < highlightWidth)
                        Console.Write(new string(' ', highlightWidth - itemText.Length));

                    Console.ResetColor();
                }
                else
                    Console.Write(new string(' ', highlightWidth));
            }


            
            if (_selectedIndex >= 0 && _selectedIndex < _items.Count)
            {
                int rightPanelStartX = _width / 2 + 3;
                int rightPanelWidth = _width / 2 - 5;

                for (int row = _height / 12; row < _height / 6; row++)
                {
                    Console.SetCursorPosition(rightPanelStartX, row);
                    Console.Write(new string(' ', rightPanelWidth));
                }
                for (int row = _height / 6 + 1; row < _height - 3; row++)
                {
                    Console.SetCursorPosition(rightPanelStartX, row);
                    Console.Write(new string(' ', rightPanelWidth));
                }

                string name = _items[_selectedIndex].Name.ToUpper();
                int nameX = rightPanelStartX + (rightPanelWidth - name.Length) / 2;
                Console.SetCursorPosition(nameX, (_height / 6 - _height / 12));
                Console.ForegroundColor = _items[_selectedIndex].InventoryColor;
                Console.Write(name);
                Console.ResetColor();

                int descY = _height / 6 + 6;
                Console.SetCursorPosition(rightPanelStartX, descY);
                Console.ForegroundColor = ConsoleColor.Yellow;
                string descr = $"[┼] {_items[_selectedIndex].Description}";
                List<string> descrLines = SplitMessage(descr, rightPanelWidth);
                for (int j = 0; j < descrLines.Count; j++)
                {
                    Console.Write(descrLines[j]);
                    Console.SetCursorPosition(rightPanelStartX, ++descY);
                }

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                int specialY = descY + 2;
                Console.SetCursorPosition(rightPanelStartX, specialY);
                string special = $"{{!}} {_items[_selectedIndex].Special}";
                List<string> specialLines = SplitMessage(special, rightPanelWidth);
                for (int j = 0; j < specialLines.Count; j++)
                {
                    Console.Write(specialLines[j]);
                    Console.SetCursorPosition(rightPanelStartX, ++specialY);
                }

            }

            
            Console.ResetColor();
            Console.SetCursorPosition(3, _height - 3);
            int curr = _items.Count > 0 ? _selectedIndex + 1 : 0;
            Console.Write($"[{curr}/{_items.Count}] │ [W/S] - Листать Вверх/Вниз │ [Enter] - Экипировать");
        }
        private void DrawWeapons()
        {
            TabType = TabTypes.Weapons;

            int highlightWidth = _width / 2 - 2; 

            for (int i = 0; i < _itemsPerPage; i++)
            {
                int itemIndex = _scrollOffset + i;
                int cursorY = (i + 5) + i;

                Console.SetCursorPosition(1, cursorY);

                if (itemIndex < _weapons.Count)
                {
                    
                    if (itemIndex == _selectedIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.Yellow;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    else
                        Console.ResetColor();

                    var weapon = _weapons[itemIndex];
                    string mark = Core.Game.Hero.EquippedWeapon == weapon ? "[X]" : "[ ]";
                    string weaponText = $"{mark} {weapon.Name}";

                    
                    if (weaponText.Length > highlightWidth)
                        weaponText = weaponText.Substring(0, highlightWidth);

                    for (int k = 0; k < weaponText.Length; k++)
                    {
                        if(itemIndex != _selectedIndex)
                        {
                            if (k < 3)
                                Console.ForegroundColor = ConsoleColor.White;
                            else
                                Console.ForegroundColor = weapon.InventoryColor;
                        }
                        Console.Write(weaponText[k]);
                    }

                    if (weaponText.Length < highlightWidth)
                        Console.Write(new string(' ', highlightWidth - weaponText.Length));

                    Console.ResetColor();
                }
                else
                    Console.Write(new string(' ', highlightWidth));
            }

            
            
            if (_selectedIndex >= 0 && _selectedIndex < _weapons.Count)
            {
                int rightPanelStartX = _width / 2 + 3;
                int rightPanelWidth = _width / 2 - 5;

                
                for (int row = _height / 12; row < _height / 6; row++)
                {
                    Console.SetCursorPosition(rightPanelStartX, row);
                    Console.Write(new string(' ', rightPanelWidth));
                }

                
                for (int row = _height / 6 + 1; row < _height - 3; row++)
                {
                    Console.SetCursorPosition(rightPanelStartX, row);
                    Console.Write(new string(' ', rightPanelWidth));
                }

                
                string name = _weapons[_selectedIndex].Name.ToUpper();
                int nameX = rightPanelStartX + (rightPanelWidth - name.Length) / 2;
                Console.SetCursorPosition(nameX, (_height / 6 - _height/12));
                Console.ForegroundColor = _weapons[_selectedIndex].InventoryColor;
                Console.Write(name);
                Console.ResetColor();

                int dmgY = _height / 6 + 6;
                Console.ForegroundColor = ConsoleColor.Cyan;
                string dmgText = $"{{^}} Урон: [{_weapons[_selectedIndex].Damage}]";
                int dmgX = rightPanelStartX;
                Console.SetCursorPosition(dmgX, dmgY);
                Console.Write(dmgText);



                int descY = dmgY + 4;
                Console.SetCursorPosition(rightPanelStartX, descY);
                Console.ForegroundColor = ConsoleColor.Yellow;
                string descr =  $"[┼] {_weapons[_selectedIndex].Description}";
                List<string> descrLines = SplitMessage(descr, rightPanelWidth);
                for (int j = 0; j < descrLines.Count; j++)
                {
                    Console.Write(descrLines[j]);
                    Console.SetCursorPosition(rightPanelStartX, ++descY);
                }

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                int specialY = descY + 2;
                Console.SetCursorPosition(rightPanelStartX, specialY);
                string special = $"{{!}} {_weapons[_selectedIndex].Special}";
                List<string> specialLines = SplitMessage(special, rightPanelWidth);
                for (int j = 0; j < specialLines.Count; j++)
                {
                    Console.Write(specialLines[j]);
                    Console.SetCursorPosition(rightPanelStartX, ++specialY);
                }


            }

            Console.ResetColor();
            Console.SetCursorPosition(3, _height - 3);
            Console.Write($"[{_selectedIndex + 1}/{_weapons.Count}] │ [W/S] - Листать Вверх/Вниз │ [Enter] - Экипировать");
        }
        private void DrawCore()
        {
            switch (TabType)
            {
                case TabTypes.Weapons:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case TabTypes.Items:
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    break;
                case TabTypes.Bestiary:
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    break;
                case TabTypes.Save:
                    break;
                default:
                    break;
            }
            
            for (int i = 3; i < _height; i++)
            {
                Console.SetCursorPosition(0, i);

                if (i == _height - 1)
                    Console.Write("└");
                else
                    Console.Write("│");

                Console.SetCursorPosition(_width / 2, i);
                if (i == _height - 1)
                    Console.Write("┴");
                else
                    Console.Write("│");

                Console.SetCursorPosition(_width, i);
                if (i == _height - 1)
                    Console.Write("┘");
                else
                    Console.Write("│");
            }
            for (int i = 1; i < _width; i++)
            {
                Console.SetCursorPosition(i, _height - 1);
                if (i == _width / 2 || i == _width)
                    continue;
                Console.Write("─");


            }
            for (int i = 0; i <= _width; i++)
            {
                if (i == 0)
                {
                    Console.SetCursorPosition(i, 0);
                    Console.Write("┌");
                    Console.SetCursorPosition(i, 1);
                    Console.Write("│");
                    Console.SetCursorPosition(i, 2);
                    Console.Write("├");
                }
                else if (i == _width / 4)
                {
                    Console.SetCursorPosition(i, 0);
                    Console.Write("┬");
                    Console.SetCursorPosition(i, 1);
                    Console.Write("│");
                    Console.SetCursorPosition(i, 2);
                    Console.Write("┴");
                }
                else if (i == _width / 2)
                {
                    Console.SetCursorPosition(i, 0);
                    Console.Write("┬");
                    Console.SetCursorPosition(i, 1);
                    Console.Write("│");
                    Console.SetCursorPosition(i, 2);
                    Console.Write("┼");
                }
                else if (i == 3 * _width / 4)
                {
                    Console.SetCursorPosition(i, 0);
                    Console.Write("┬");
                    Console.SetCursorPosition(i, 1);
                    Console.Write("│");
                    Console.SetCursorPosition(i, 2);
                    Console.Write("┴");
                }
                else if (i == _width)
                {
                    Console.SetCursorPosition(i, 0);
                    Console.Write("┐");
                    Console.SetCursorPosition(i, 1);
                    Console.Write("│");
                    Console.SetCursorPosition(i, 2);
                    Console.Write("┤");
                }
                else
                {
                    Console.SetCursorPosition(i, 0);
                    Console.Write("─");
                    Console.SetCursorPosition(i, 2);
                    Console.Write("─");
                }

                if (i - 1 > _width / 2)
                {
                    Console.SetCursorPosition(i - 1, _height / 6);
                    Console.Write("─");
                }

                if (i + 1 < _width / 2)
                {
                    Console.SetCursorPosition(i + 1, _height - 5);
                    Console.Write("─");
                }

            }
        }
        private void DrawTabs()
        {
            if (TabType == TabTypes.Weapons)
                Console.ForegroundColor = ConsoleColor.Yellow;
            else
                Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(1, 1);
            Console.Write("ОРУЖИЕ [R]".PadLeft(_width / 8));
            if (TabType == TabTypes.Items)
                Console.ForegroundColor = ConsoleColor.Yellow;
            else
                Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(_width / 4 + 1, 1);
            Console.Write("ПРЕДМЕТЫ [T]".PadLeft(_width / 7));
            if (TabType == TabTypes.Bestiary)
                Console.ForegroundColor = ConsoleColor.Yellow;
            else
                Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(_width / 2 + 1, 1);
            Console.Write("БЕСТИАРИЙ [Y]".PadLeft(2 * _width / 14));
            if (TabType == TabTypes.Save)
                Console.ForegroundColor = ConsoleColor.Yellow;
            else
                Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(3 * _width / 4 + 1, 1);
            Console.Write("СОХРАНИТЬ И ВЫЙТИ [L]".PadLeft(3 * _width / 24));


        }
        public static List<string> SplitMessage(string message, int maxWidth)
        {
            List<string> lines = new List<string>();

            if (string.IsNullOrEmpty(message) || maxWidth <= 0)
            {
                if (!string.IsNullOrEmpty(message))
                    lines.Add(message);
                return lines;
            }

            if (message.Length <= maxWidth && !message.Contains('\\'))
            {
                lines.Add(message);
                return lines;
            }

            int currentIndex = 0;

            while (currentIndex < message.Length)
            {
                int segmentLength = Math.Min(maxWidth, message.Length - currentIndex);
                int bSlashIndex = message.IndexOf('\\', currentIndex, segmentLength);

                if (bSlashIndex != -1 && bSlashIndex < currentIndex + maxWidth)
                {
                    if (bSlashIndex > currentIndex)
                    {
                        string beforeSlash = message.Substring(currentIndex, bSlashIndex - currentIndex);
                        lines.Add(beforeSlash);
                    }
                    lines.Add("");
                    currentIndex = bSlashIndex + 1;
                    continue;
                }
                segmentLength = Math.Min(maxWidth, message.Length - currentIndex);
                if (currentIndex + segmentLength < message.Length)
                {
                    
                    int lastSpace = message.LastIndexOf(' ', currentIndex + segmentLength - 1, segmentLength);

                    if (lastSpace > currentIndex || (lastSpace == currentIndex && currentIndex > 0))
                        segmentLength = lastSpace - currentIndex + 1;
                    else if (lastSpace == -1 || lastSpace == currentIndex)
                    {
                        int nextSpace = message.IndexOf(' ', currentIndex + segmentLength);
                        if (nextSpace != -1)
                        {
                            segmentLength = nextSpace - currentIndex + 1;
                        }
                    }
                }
                string segment = message.Substring(currentIndex, segmentLength);

                bool canTrimEnd = true;
                if (currentIndex + segmentLength < message.Length &&
                    message[currentIndex + segmentLength] != ' ')
                {
                    bool hasNonSpace = false;
                    for (int i = currentIndex; i < currentIndex + segmentLength; i++)
                    {
                        if (!char.IsWhiteSpace(message[i]))
                        {
                            hasNonSpace = true;
                            break;
                        }
                    }
                    canTrimEnd = hasNonSpace;
                }

                lines.Add(canTrimEnd ? segment.TrimEnd() : segment);
                lines.Add("");
                currentIndex += segmentLength;
            }

            return lines;
        }


    }
}

