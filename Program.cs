using System.Diagnostics;

namespace SpaceInvaders
{
    internal class Program
    {
        static Stopwatch sw = new Stopwatch();
        static Random r = new Random();
        static char[,] map = new char[10, 45];
        static char[] playerLayer = new char[45];
        static bool gameRunning = true;
        static int cursorPositionX = 0;
        static int cursorPositionY = 0;
        static void GeneratePlayer()
        {
            for (int i = 0; i < playerLayer.Length; i++)
            {
                playerLayer[i] = ' ';
            }

            playerLayer[Convert.ToInt32((playerLayer.Length / 2))] = 'P';
        }
        static void DisplayPlayer()
        {
            
            foreach (char item in playerLayer)
            {
                Console.Write(item);
            }
        }
        static void GenerateMap()
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    map[i, j] = ' ';
                }
            }
        }
        static void GenerateEnemy()
        {
            int sorokSzama = r.Next(3, 6);
            for (int i = 1; i < sorokSzama; i++)
            {
                for (int j = 7; j < map.GetLength(1) - 7; j++)
                {
                    map[i, j] = '@';
                }
            }
        }
        static void GenerateBaricade()
        {
            for (int j = 7; j < map.GetLength(1) - 7; j++)
            {
                if (j % 5 == 0)
                {
                    map[(map.GetLength(0) - 1), j] = ' ';
                }
                else
                {
                    map[(map.GetLength(0) - 1), j] = '▀';
                }
            }
        }
        static void DisplayMap()
        {
            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    Console.Write(map[i, j]);
                }
                Console.WriteLine();
            }
        }
        static void Bullet()
        {
            int bulletX = map.GetLength(1) / 2;
            int bulletY = map.GetLength(0) - 2;
            
            bulletY = map.GetLength(0) - 1;

            while (bulletY > 0)
            {

                map[bulletY, bulletX] = '|';

                Thread.Sleep(250);

                map[bulletY, bulletX] = ' ';

                bulletY--;
            }
        }

        static void MovePlayerLeft()
        {
            int playerPosition = 0;
            for (int i = playerLayer.Length - 1; i >= 0; i--)
            {
                if (playerLayer[i] == 'P' && i != playerLayer.Length)
                {
                    playerPosition = i;
                }
            }
            playerLayer[playerPosition] = ' ';
            playerLayer[playerPosition + 1] = 'P';
        }
        static void MovePlayerRight()
        {
            int playerPosition = 0;
            for (int i = playerLayer.Length - 1; i >= 0; i--)
            {
                if (playerLayer[i] == 'P' && i != 0)
                {
                    playerPosition = i;
                }
            }
            playerLayer[playerPosition] = ' ';
            playerLayer[playerPosition - 1] = 'P';
        }
        static void CalculateCursorPosition()
        {
            cursorPositionX += map.GetLength(0);
            cursorPositionY += map.GetLength(1);
            cursorPositionY += playerLayer.Length;
            Console.SetCursorPosition(cursorPositionX, cursorPositionY);
        }
        static void Main(string[] args)
        {
            sw.Start();
            GenerateMap();
            GenerateEnemy();
            GenerateBaricade();
            GeneratePlayer();
            DisplayMap();
            DisplayPlayer();
            
            while (gameRunning)
            {
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.D)
                {
                    MovePlayerLeft();
                    DisplayMap();
                    DisplayPlayer();
                    CalculateCursorPosition();
                }
                else if (keyInfo.Key == ConsoleKey.A)
                {
                    MovePlayerRight();
                    DisplayMap();
                    DisplayPlayer();
                    CalculateCursorPosition();
                }
                else if (keyInfo.Key == ConsoleKey.Spacebar)
                {
                    Bullet();
                    DisplayMap();
                    DisplayPlayer();
                    CalculateCursorPosition();
                }
                DisplayMap();
                DisplayPlayer();
                CalculateCursorPosition();
            }
        }

    }
}