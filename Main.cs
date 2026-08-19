using System;
using System.IO;

using DebugTools;

/*
To-Do {
    * Make it so it doesn't crash if 
      you write "Potato"
}
*/

public class Main
{
    public void Run()
    {
        FileManager fileManager = new FileManager();

        bool isRunning = true;
        while (isRunning)
        {
            string?[] stringFiles = Directory.GetFiles(Directory.GetCurrentDirectory())
                                            .Select(Path.GetFileName)
                                            .ToArray();
            List<FileInfo> infoFiles = GetFileInfos(stringFiles);

            Console.Clear();

            Console.WriteLine("File Manager");
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("(D) to delete files | (M) to make a file | (Q) to quit");
            Console.WriteLine("--------------------------------------------------------");

            fileManager.DisplayList(infoFiles);
            Console.WriteLine("=======================================================");

            Console.Write(": ");
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.D:
                    fileManager.DeletionMenu(infoFiles);
                    break;
                case ConsoleKey.M:
                    fileManager.MakeMenu();
                    break;
                case ConsoleKey.Q:
                    isRunning = false;
                    break;
            }
        }
    }
    private List<FileInfo> GetFileInfos(string[] files)
    {
        List<FileInfo> infoFiles = new List<FileInfo>();
        for (int i = 0; i < files.Length; i++)
        {
            infoFiles.Add(new FileInfo(files[i]));
        }

        return infoFiles;
    }
}