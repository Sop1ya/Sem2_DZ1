using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem2_SuperDz1
{
    internal class PlayerProfile
    {
        private string playerName;
        public string PlayerName
        {
            get
            {
                return playerName;
            }
        }    
            

        private int maxLevel = 1;
        public int MaxLevel
        { 
            get 
            { 
                return maxLevel; 
            }
            set
            {
                maxLevel = value;
            }
        }

        private int score = 0;
        public int Score
        { get { return score; } }

        public void AddScore(int xp)
        {
            score+= xp;
        }
        

        public PlayerProfile(string playerName, int maxlevel = 1,int score = 0)
        {
            this.playerName = playerName;
            this.score = score;
            this.maxLevel = maxlevel;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Имя активного игрока: {playerName}, счет: {score}");
        }




    }
}
