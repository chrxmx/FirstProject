//Console. Title = "Üdvözlö";
//Console. Write("add meg a neved");
//string name = Console.ReadLineC;
//Console. WriteLine($"Szia {name)!");
//Console WindowHeight;
//Console. Windowwidth;
//Console. SetCursorPosition( 0, 0 );
//var position = Console.GetCursorPositionQ;
//position. Top, position. Left //Console. WindowLeftO;
//Console. WindowTopO;
//Console. ForegroundColor = ConsoleColor Green;
//Console. BackgroundColor = ConsoLeCoLor.Green;
//Thread.Sleep(miLisec);
#pragma warning disable CA1416 // Validate platform compatibility
using System.ComponentModel;

namespace DrawingProject

{
    internal class Program
    {

        static void Main(string[] args)
        {
            char[,] canvas = new char[Console.WindowHeight, Console.WindowWidth];
            ConsoleColor[,] foreground = new ConsoleColor[Console.WindowHeight, Console.WindowWidth];
            ConsoleColor[,] background = new ConsoleColor[Console.WindowHeight, Console.WindowWidth];

            for (int y = 0; y < Console.WindowHeight; y++)
            {
                for (int x = 0; x < Console.WindowWidth; x++)
                {
                    canvas[y, x] = ' ';
                    foreground[y, x] = ConsoleColor.Gray;
                    background[y, x] = ConsoleColor.Black;
                }
            }
            DrawEdges();
            Menu();
            Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
            Console.ReadKey(); ;
            char drawchar = '█';
            while (true)
            {
                var key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.Escape:
                        Menu();
                        RestoreCanvas(canvas, foreground, background);
                        break;
                    case ConsoleKey.UpArrow:
                        if (Console.CursorTop > 0)
                        {
                            Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop - 1);
                        }
                        DrawCharacter(canvas, foreground, background, drawchar);
                        break;
                    case ConsoleKey.DownArrow:
                        if (Console.CursorTop < Console.WindowHeight - 2)
                        {
                            Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop + 1);
                        }
                        if (Console.CapsLock)
                        {
                            Console.Write(drawchar);
                            Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop + 1);
                        }
                        break;
                    case ConsoleKey.LeftArrow:
                        if (Console.CursorLeft > 1)
                        {
                            Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
                        }
                        if (Console.CapsLock)
                        {
                            Console.Write(drawchar);
                            Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
                        }
                        break;
                    case ConsoleKey.RightArrow:
                        if (Console.CursorLeft < Console.WindowWidth - 2)
                        {
                            Console.SetCursorPosition(Console.CursorLeft + 1, Console.CursorTop);
                        }
                        if (Console.CapsLock)
                        {
                            Console.Write(drawchar);
                            Console.SetCursorPosition(Console.CursorLeft + 1, Console.CursorTop);
                        }
                        break;
                    case ConsoleKey.Spacebar:
                        DrawCharacter(canvas, foreground, background, drawchar);
                        break;
                    case ConsoleKey.F1:
                        drawchar = '█';
                        break;
                    case ConsoleKey.F2:
                        drawchar = '▓';
                        break;
                    case ConsoleKey.F3:
                        drawchar = '▒';
                        break;
                    case ConsoleKey.F4:
                        drawchar = '░';
                        break;
                    case ConsoleKey.D1:
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    case ConsoleKey.D2:
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                    case ConsoleKey.D3:
                        Console.ForegroundColor = ConsoleColor.Blue;
                        break;
                    case ConsoleKey.D4:
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        break;
                    case ConsoleKey.D5:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        break;
                    case ConsoleKey.D6:
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;
                    case ConsoleKey.D7:
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                        break;
                    case ConsoleKey.D8:
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                    case ConsoleKey.D9:
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        break;
                    case ConsoleKey.Delete:
                        Console.Write(" ");
                        Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
                        break;
                    case ConsoleKey.Backspace:
                        Console.Write(" ");
                        Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
                        break;
                    case ConsoleKey.Subtract:
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        break;
                    case
                        ConsoleKey.Add:
                        Console.ForegroundColor = ConsoleColor.White;
                        break;
                    case ConsoleKey.F:
                        Console.BackgroundColor = ConsoleColor.Red;
                        Console.Clear();
                        DrawEdges();
                        break;
                    case ConsoleKey.C:
                        Console.Clear();
                        DrawEdges();
                        Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
                        break;
                }

            }

        }
        private static void DrawCharacter(char[,] canvas, ConsoleColor[,] foreground, ConsoleColor[,] background, char drawchar)
        {
            int x = Console.CursorLeft;
            int y = Console.CursorTop;
                    
            canvas[y, x] = drawchar;
            foreground[y, x] = Console.ForegroundColor;
            background[y, x] = Console.BackgroundColor;

            Console.Write(drawchar);
        }
        private static void RestoreCanvas(char[,] canvas, ConsoleColor[,] foreground, ConsoleColor[,] background)
        {
            Console.Clear();
            DrawEdges();

            for (int y = 1; y < Console.WindowHeight - 1; y++)
            {
                for (int x = 1; x < Console.WindowWidth - 1; x++)
                {
                    if (canvas[y, x] != ' ')
                    {
                        Console.SetCursorPosition(x, y);
                        Console.ForegroundColor = foreground[y, x];
                        Console.BackgroundColor = background[y, x];
                        Console.Write(canvas[y, x]);
                    }
                }
            }

            Console.ResetColor();
            Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
        }

        private static int Menu()
        {
            string[] options = { "Letrehozas", "Betoltes", "Mentes", "Kilepes" };
            int selected = 0;
            ConsoleKey key;
            do
            {
                DrawMenu(options, selected);
                key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow)
                {
                    selected = (selected - 1 + options.Length) % options.Length;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selected = (selected + 1) % options.Length;
                }
                else if (key == ConsoleKey.Enter)
                {
                    switch (selected)
                    {
                        case 0:
                            Console.Clear();
                            DrawEdges();
                            saveSlot();
                            break;
                        case 1:
                            Console.Clear();
                            DrawEdges();
                            saveSlot();
                            break;
                        case 2:
                            Console.Clear();
                            DrawEdges();
                            saveSlot();
                            break;
                        case 3:
                            Environment.Exit(0);
                            break;
                    }
                }

            } while (key != ConsoleKey.Enter);
            Console.ResetColor();
            Console.Clear();
            DrawEdges();
            Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
            return selected;
        }
        private static int Slots()
        {
            string[] options = { "Slot 1", "Slot 2", "Slot 3", "Slot 4" };
            int selected = 0;
            ConsoleKey key;
            do
            {
                DrawMenu(options, selected);
                key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow)
                {
                    selected = (selected - 1 + options.Length) % options.Length;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selected = (selected + 1) % options.Length;
                }
                else if (key == ConsoleKey.Backspace)
                {
                    Menu();
                }
                else if (key == ConsoleKey.Enter)
                {
                    switch (selected)
                    {
                        case 0:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 1:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 2:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 3:
                            Console.Clear();
                            DrawEdges();
                            break;
                    }
                }
            } while (key != ConsoleKey.Enter);
            Console.ResetColor();
            Console.Clear();
            DrawEdges();
            Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
            return selected;
        }
        private static int NameSlot()
        {
            string[] options = { "" };
            int selected = 0;
            ConsoleKey key;
            do
            {
                DrawMenu(options, selected);
                key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow)
                {
                    selected = (selected - 1 + options.Length) % options.Length;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selected = (selected + 1) % options.Length;
                }
                else if (key == ConsoleKey.Backspace)
                {
                    Slots();
                }
                else if (key == ConsoleKey.Enter)
                {
                    switch (selected)
                    {
                        case 0:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 1:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 2:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 3:
                            Console.Clear();          
                            DrawEdges();
                            break;
                    }
                }
            } while (key != ConsoleKey.Enter);
            Console.ResetColor();
            Console.Clear();
            DrawEdges();
            Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
            return selected;
        }
        private static int saveSlot()
        {
            string[] options = {"Jelenlegi"};
            int selected = 0;
            ConsoleKey key;
            do
            {
                DrawMenu(options, selected);
                key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.UpArrow)
                {
                    selected = (selected - 1 + options.Length) % options.Length;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selected = (selected + 1) % options.Length;
                }
                else if (key == ConsoleKey.Backspace)
                {
                    Slots();
                }
                else if (key == ConsoleKey.Enter)
                {
                    switch (selected)
                    {
                        case 0:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 1:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 2:
                            Console.Clear();
                            DrawEdges();
                            break;
                        case 3:
                            Console.Clear();
                            DrawEdges();
                            break;
                    }
                }
            } while (key != ConsoleKey.Enter);
            Console.ResetColor();
            Console.Clear();
            DrawEdges();
            Console.SetCursorPosition(Console.WindowWidth / 2, Console.WindowHeight / 2);
            return selected;
        }
        private static void DrawMenu(string[] options, int selected)

        {
            int width = 35;
            int startX = (Console.WindowWidth - width) / 2;
            int startY = (Console.WindowHeight - options.Length * 2) / 2;
            Console.Clear();
            DrawEdges();
            for (int i = 0; i < options.Length; i++)
            {
                Console.SetCursorPosition(startX, startY + i * 2);
                if (i == selected)
                {
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.DarkGray;

                    Console.ForegroundColor = ConsoleColor.White;
                }
                string text = "  " + options[i];
                Console.Write(text.PadRight(width));
                Console.ResetColor();
            }
        }
        private static void DrawEdges()
        {
            Console.Write("╔");
            {
                for (int i = 0; i < Console.WindowWidth - 2; i++)
                {
                    Console.Write("═");
                }

            }
            Console.Write("╗");
            for (int i = 0; i < Console.WindowHeight - 2; i++)
            {
                Console.WriteLine("║");

            }
            Console.Write("╚");
            for (int i = 0; i < Console.WindowWidth - 2; i++)
            {
                Console.Write("═");
            }
            Console.Write("╝");
            for (int i = 1; i < Console.WindowHeight - 1; i++)
            {
                Console.SetCursorPosition(Console.WindowWidth - 1, i);
                Console.WriteLine("║");
            }
        }
    }
}
//╔═╗║╚╝█░▒▓
//1. keret kirajzolasa 
//2. kurzor mozgatasa(nyilakkal) -> keretből nem mehetsz ki 
//3. space-re kiirsz karaktereket 
//4. karakter beallitasa (F1-F4) 
//5. alap karakterszin beallitasa D1-... 
//6. -ra dark verzio +-ra visszaáll
//7. background color
//8. delete & backspace -> törlés
//9. caps lock -> kurzor csikot húz