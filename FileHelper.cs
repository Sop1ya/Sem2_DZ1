using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem2_SuperDz1
{
    internal static class FileHelper
    {
        public static void DirectoryExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

        }

        public static void FileExists(string path)
        {
            if (!File.Exists(path))
            {
                File.Create(path);
            }
        }
        public static string ReadFile(string path)
        {
            FileExists(path);
            return File.ReadAllText(path);
        }

        public static void WriteFile(string path, string content)
        {
            File.AppendAllText(path, content);
            //Console.WriteLine("///выполнено сохранение ");
        }
        public static void RewriteFile(string path, string content)
        {
            File.WriteAllText(path, content);
            //Console.WriteLine("///выполнена перезапись ");
        }

    }
}
