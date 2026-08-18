using System;
using System.IO;

using DebugTools;

/*
To-Do {
    * Change the controls UI
    * Implement creating files
}
*/

public class Main
{
    public void Run()
    {
        FileDebug.CreateFile("test", 5);

        FileManager fileManager = new FileManager();

        string?[] stringFiles = Directory.GetFiles(Directory.GetCurrentDirectory())
                                         .Select(Path.GetFileName)
                                         .ToArray();
        List<FileInfo> infoFiles = GetFileInfos(stringFiles);

        bool isRunning = true;
        if (isRunning)
        {
            Console.Clear();

            Console.WriteLine("===========================");
            Console.WriteLine("       File Manager        ");
            Console.WriteLine("===========================");

            fileManager.DisplayList(infoFiles);
            Console.WriteLine("---------------------------");

            Console.WriteLine("(D) to delete files");
            Console.WriteLine("(M) to make a file");
            Console.WriteLine("(Q) to quit");

            Console.Write(": ");
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.D:
                    fileManager.DeletionMenu(infoFiles);
                    break;
                case ConsoleKey.M:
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