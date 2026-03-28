using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem2_SuperDz1
{
    internal static class SaveSystem
    {
        //private static string DirectoryName = "saveDirectory";
        private static string FileName = "players.txt";
       


        public static void Save(string content)
        {
            string directoryPath = Directory.GetCurrentDirectory();
            //string directoryPath = Path.Combine(Directory.GetCurrentDirectory() + @"\players.txt");
            FileHelper.DirectoryExists(directoryPath);
            string filePath = Path.Combine(directoryPath, FileName);
            FileHelper.FileExists(filePath);
            FileHelper.RewriteFile(filePath, content);
        }

        public static string Load()
        {
            string directoryPath = Path.Combine(Directory.GetCurrentDirectory());
            FileHelper.DirectoryExists(directoryPath);
            string filePath = Path.Combine(directoryPath, FileName);
            FileHelper.FileExists(filePath);
            return FileHelper.ReadFile(filePath);

        }
    }
}
