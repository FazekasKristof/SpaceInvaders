using System.Diagnostics;

namespace SpaceInvaders
{
    internal class Program
    {
        static Stopwatch sw = new Stopwatch();
        static char[,] map = new char[10, 45];
        static char[] playerLayer = new char[45];
        static bool again = true;
        static bool gameRunning = true;
        static int bulletSpeed = 100;
        static int barricadeGap = 1;
        static void GeneratePlayer()
        {
            for (int i = 0; i < playerLayer.Length; i++)
            {
                playerLayer[i] = ' ';
            }

            playerLayer[Convert.ToInt32((playerLayer.Length / 2))] = 'A';
        }
        static void SelectDifficulty()
        {
            int difficulty = -1;
            int enemyMultiplier = 0;
            
            do
            {
                Console.WriteLine("Select difficulty!");
                Console.WriteLine("Easy (0), Medium (1), Normal (2), Hard (3), Extreme (4)");
                Console.Write("Type the difficulty number: ");
                difficulty = Convert.ToInt32(Console.ReadLine());

                switch (difficulty)
                {
                    case 0:
                        enemyMultiplier = 2;
                        break;
                    case 1:
                        enemyMultiplier = 3;
                        break;
                    case 2:
                        enemyMultiplier = 4;
                        break;
                    case 3:
                        enemyMultiplier = 5;
                        break;
                    case 4:
                        enemyMultiplier = 6;
                        break;
                    default:
                        enemyMultiplier = -1;
                        break;
                }

                if (enemyMultiplier == -1)
                {
                    Console.WriteLine("Invalid value!");
                    Console.WriteLine("Try again!");
                }
            } while (enemyMultiplier < 0);

            Console.Clear();
            SelectCheats(enemyMultiplier);
        }
        static void SelectCheats(int enemyMultiplier)
        {
            string answer;

            do
            {
                Console.WriteLine("Do you want enable cheats?");
                Console.WriteLine("Yes (y) or No (n)?");
                Console.Write("Answer: ");
                answer = Console.ReadLine();
                answer = answer.ToLower();
                
                if (answer != "n" || answer != "y")
                {
                    Console.WriteLine("Invalid value!");
                    Console.WriteLine("Try again!");
                }

            } while (answer != "y" && answer != "n");

            if (answer == "y")
            {
                Console.Clear();
                Console.WriteLine("Enter a value for bullet speed!");
                Console.WriteLine("The default is 100ms.");
                Console.WriteLine("Type 0 for default value!");
                Console.Write("Value: ");
                bulletSpeed = Convert.ToInt32(Console.ReadLine());

                if (bulletSpeed == 0)
                {
                    bulletSpeed = 100;
                }

                Console.Clear();
                Console.WriteLine("Enter a value for barricade gap!");
                Console.WriteLine("The default is 1");
                Console.Write("Value: ");
                barricadeGap = Convert.ToInt32(Console.ReadLine());
            }

            Console.Clear();
            GenerateMap();
            GenerateEnemy(enemyMultiplier);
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
        static void GenerateEnemy(int enemyMultiplier)
        {
            for (int i = 1; i <= enemyMultiplier; i++)
            {
                for (int j = 7; j < map.GetLength(1) - 7; j++)
                {
                    map[i, j] = '@';
                }
            }
        }
        static void GenerateBarricade(int barricadeGap)
        {
            for (int j = 7; j < map.GetLength(1) - 7; j++)
            {
                if (j % (5 * barricadeGap) == 0)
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
        static void PlayerAttack(int bulletSpeed)
        {
            int playerPostion = -1;
            for (int i = playerLayer.Length - 1; i >= 0; i--)
            {
                if (playerLayer[i] == 'A')
                {
                    playerPostion = i;
                }
            }

            for (int i = map.GetLength(0); i > 0; i--)
            {
                if (playerPostion != -1)
                {
                    Console.SetCursorPosition(playerPostion, i - 1);
                    Console.Write('|');
                    map[i - 1, playerPostion] = ' ';
                    Thread.Sleep(bulletSpeed);
                    Console.SetCursorPosition(playerPostion, i - 1);
                    Console.Write(' ');
                }
            }
        }
        static void MoveEnemy()
        {
            for (int i = map.GetLength(0) - 2; i >= 0; i--)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    if (map[i, j] == '@' && map[i + 1, j] == ' ')
                    {
                        map[i, j] = ' ';
                        map[i + 1, j] = '@';

                        Console.SetCursorPosition(j, i);
                        Console.Write(' ');
                        Console.SetCursorPosition(j, i + 1);
                        Console.Write('@');
                    }
                }
            }
        }
        static void MovePlayerLeft()
        {
            int playerPosition = -1;
            for (int i = playerLayer.Length - 1; i >= 0; i--)
            {
                if (playerLayer[i] == 'A')
                {
                    playerPosition = i;
                }
            }
            if (playerPosition < playerLayer.Length - 1 && playerPosition >= 0)
            {
                playerLayer[playerPosition] = ' ';
                playerLayer[playerPosition + 1] = 'A';
                Console.SetCursorPosition(playerPosition, map.GetLength(0));
                Console.Write(' ');
                Console.SetCursorPosition(playerPosition + 1, map.GetLength(0));
                Console.Write('A');
            }
        }
        static void MovePlayerRight()
        {
            int playerPosition = -1;
            for (int i = playerLayer.Length - 1; i >= 0; i--)
            {
                if (playerLayer[i] == 'A')
                {
                    playerPosition = i;
                }
            }
            if (playerPosition < playerLayer.Length && playerPosition > 0)
            {
                playerLayer[playerPosition] = ' ';
                playerLayer[playerPosition - 1] = 'A';
                Console.SetCursorPosition(playerPosition, map.GetLength(0));
                Console.Write(' ');
                Console.SetCursorPosition(playerPosition - 1, map.GetLength(0));
                Console.Write('A');
            }
        }
        static void CheckGameWinning()
        {
            int enemyCount = 0;

            for (int i = 0; i < map.GetLength(0); i++)
            {
                for (int j = 0; j < map.GetLength(1); j++)
                {
                    if (map[i, j] == '@')
                    {
                        enemyCount++;
                    }
                }
            }

            if (enemyCount == 0)
            {
                gameRunning = false;
                Console.Clear();
                Console.WriteLine(" __   __  ___  _   _");
                Console.WriteLine(" \\ \\ / / / _ \\| | | |");
                Console.WriteLine("  \\ V / | | | | | | |");
                Console.WriteLine("   | |  | |_| | |_| |");
                Console.WriteLine("   |_|   \\___/ \\___/");
                Console.WriteLine();
                Console.WriteLine(" __        _____  _   _");
                Console.WriteLine(" \\ \\      / / _ \\| \\ | |");
                Console.WriteLine("  \\ \\ /\\ / / | | |  \\| |");
                Console.WriteLine("   \\ V  V /| |_| | |\\  |");
                Console.WriteLine("    \\_/\\_/  \\___/|_| \\_|");
                PlayAgain();
            }

        }
        static void CheckGameLosing()
        {
            bool anyArrivedEnemy = false;

            for (int j = 0; j < map.GetLength(1); j++)
            {
                if (map[map.GetLength(0) - 1, j] == '@')
                {
                    anyArrivedEnemy = true;
                }
            }

            if (anyArrivedEnemy)
            {
                gameRunning = false;
                Console.Clear();
                Console.WriteLine("   ____    _    __  __ _____");
                Console.WriteLine("  / ___|  / \\  |  \\/  | ____|");
                Console.WriteLine(" | |  _  / _ \\ | |\\/| |  _|");
                Console.WriteLine(" | |_| |/ ___ \\| |  | | |___");
                Console.WriteLine("  \\____/_/   \\_\\_|  |_|_____|");
                Console.WriteLine();
                Console.WriteLine("   ___  _   _____ _____");
                Console.WriteLine("  / _ \\| | | ____|  _  |");
                Console.WriteLine(" | | | | | |  _| | |_) |");
                Console.WriteLine(" | |_| | |_| |___|  _ <");
                Console.WriteLine("  \\___/ \\___/|_____|_| \\_|");
                PlayAgain();
            }

        }
        static void PlayAgain()
        {
            string answer;

            do
            {
                Console.WriteLine();
                Console.WriteLine("Do you want to play again?");
                Console.WriteLine("Yes (y), No (n)");
                Console.Write("Answer: ");
                answer = Console.ReadLine();
                answer = answer.ToLower();

                if (answer == "n")
                {
                    again = false;
                    Console.WriteLine("Thanks for playing!");
                    Thread.Sleep(500);
                }

                Console.Clear();

            } while (answer != "n" && answer != "y");
        }
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            while (again)
            {
                sw.Reset();
                gameRunning = true;
                SelectDifficulty();
                sw.Start();
                GenerateBarricade(barricadeGap);
                GeneratePlayer();
                DisplayMap();
                DisplayPlayer();

                while (gameRunning)
                {
                    if (Console.KeyAvailable)
                    {
                        ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                        if (keyInfo.Key == ConsoleKey.D)
                        {
                            MovePlayerLeft();
                        }
                        else if (keyInfo.Key == ConsoleKey.A)
                        {
                            MovePlayerRight();
                        }
                        else if (keyInfo.Key == ConsoleKey.Spacebar)
                        {
                            PlayerAttack(bulletSpeed);
                        }
                    }

                    if (sw.ElapsedMilliseconds % 1500 == 0)
                    {
                        MoveEnemy();
                    }

                    CheckGameWinning();
                    CheckGameLosing();
                }
            }

            Environment.Exit(0);
        }

    }
}