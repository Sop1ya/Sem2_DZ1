using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem2_SuperDz1
{
    internal static class Game
    {
        public static int ChooseLevel(int maxLevel)
        {
            Console.Write($"Доступные уровни: ");

            for (int i = 1; i <= maxLevel; i++)
            {
                Console.Write(i.ToString() + " ");
            }
            Console.WriteLine();
            int level;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out level) && level <= maxLevel && level >= 1)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неподходящее значение");
                }
            }

            return level;

        }
        public static void StartGame( int levelNumber)
        {
            Console.WriteLine("Игра началась!");
            Random random = new Random();
            int guessNumb;

            switch (levelNumber)
            {
                case 1:
                    Console.WriteLine("Угадай число от 1 до 10");
                    guessNumb = random.Next(1, 10);
                    break;
                case 2:
                    Console.WriteLine("Угадай число от 1 до 50");
                    guessNumb = random.Next(1, 50);
                    break;
                case 3:
                    Console.WriteLine("Угадай число от 1 до 100");
                    guessNumb = random.Next(1, 100);
                    break;
                case 4:
                    Console.WriteLine("Угадай число от 1 до 250");
                    guessNumb = random.Next(1, 250);
                    break;
                case 5:
                    Console.WriteLine("Угадай число от 1 до 1000");
                    guessNumb = random.Next(1, 1000);
                    break;
                default: guessNumb = 1; break;

            }
            int playerNumb;
            do
            {
                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out playerNumb))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Неподходящее значение");
                    }
                }

                if (playerNumb < guessNumb)
                {
                    Console.WriteLine("Больше");
                }
                else if (playerNumb > guessNumb)
                {
                    Console.WriteLine("Меньше");
                }
                else
                {
                    Console.WriteLine("Ура!! Победа!");

                }
            } while (playerNumb != guessNumb);


        }

    }
}
