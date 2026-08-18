using System;
using System.IO;

namespace DebugTools
{
    public static class FileDebug 
    {
        public static void CreateFile(string fileName, int amount)
        {
            for (int i = 0; i < amount; i++)
            {
                File.Create($"./{fileName} {i + 1}.txt"); 
            }
        }
    }
}