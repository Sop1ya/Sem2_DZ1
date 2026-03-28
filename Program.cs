using System.IO;

namespace Sem2_SuperDz1
{
    internal class Program
    {

        static int PlayerExist(string name, List<PlayerProfile> players)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (name == players[i].PlayerName)
                {
                    return i;
                }
            }
            return -1;
        }


        static void Main(string[] args)
        {

            string loadContent = SaveSystem.Load().Trim();
            string path = Path.Combine(Directory.GetCurrentDirectory() + @"\players.txt");
            string scores = FileHelper.ReadFile(path);
            string[] o = scores.Split('\n');
            string path2 = Path.Combine(Directory.GetCurrentDirectory() + @"\leaderboard.txt");
            FileHelper.FileExists(path2);
            List<PlayerProfile> players = new List<PlayerProfile>();
            List<PlayerProfile> leaderboardList = new List<PlayerProfile>();


            for (int i = 0; i <= o.Length - 4; i += 4)
            {
                string name = o[i].Split(' ')[1];
                int maxLevel = int.Parse(o[i + 1].Split(' ')[1]);
                int score = int.Parse(o[i + 2].Split(' ')[1]);
                players.Add(new PlayerProfile(name, maxLevel, score));

            }


            Console.WriteLine("введите имя игрока");

            string newName = Console.ReadLine();
            PlayerProfile activePlayer;
            int ifplayerEx = PlayerExist(newName, players);
            if (ifplayerEx == -1)
            {
                activePlayer = new PlayerProfile(newName);
                players.Add(activePlayer);
            }
            else
            {
                activePlayer = players[ifplayerEx];
                Console.WriteLine("Игрок уже существует");
            }

            

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Выберите действие");
                Console.WriteLine("1: Пройти уровень");
                Console.WriteLine("2: Выйти из игры");

                Console.Write("Ваш выбор: ");
                string userChoice = Console.ReadLine();
                Console.WriteLine();

                if (int.TryParse(userChoice, out int choice))
                {
                    switch (choice)
                    {
                        case 1:
                            {
                                int level = Game.ChooseLevel(activePlayer.MaxLevel);
                                Game.StartGame(level) ;

                                activePlayer.AddScore(level*level*10);
                                
                                if (activePlayer.MaxLevel<5)
                                {
                                    activePlayer.MaxLevel++;
                                }
                                activePlayer.ShowInfo();
                                string result = "";
                                foreach (PlayerProfile player in players)
                                {
                                    result += $"PlayerName: {player.PlayerName}\nMaxLevel: {player.MaxLevel}\nScore: {player.Score}\n---\n";
                                    
                                }
                                SaveSystem.Save(result);

                                break;
                            }


                        case 2:
                            {
                                
                                foreach (PlayerProfile player in players)
                                {
                                    leaderboardList.Add(player);
                                }
                                
                                
                                
                                leaderboardList.Sort((p1, p2) => p2.Score.CompareTo(p1.Score));
                                Console.WriteLine($"Игрок\t|\tУровень\t|\tСчёт");
                                string result2 = "";
                                foreach (PlayerProfile player in leaderboardList)
                                {
                                    Console.WriteLine($"{player.PlayerName}\t|\t{player.MaxLevel}\t|\t{player.Score}");
                                    result2 += $"PlayerName: {player.PlayerName}, Level: {player.MaxLevel}, Score: {player.Score}.\n---\n";
                                }
                                FileHelper.RewriteFile(path2, result2);


                                return;
                            }

                    }
                }
                else
                {
                    Console.WriteLine("Такого варианта нет");
                }

                
                //FileHelper.WriteFile(path, result);

            }


            



        }




    }



}
