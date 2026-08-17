using System;
using System.IO;

/*
To-Do {
    * Implement simple file deletion 
    * Implement creating files
}
*/

public class Main
{
    public void Run()
    {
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

            DisplayList(infoFiles);

            Console.WriteLine("---------------------------");

            System.Console.WriteLine("(D) to delete files");
            System.Console.WriteLine("(M) to make a file");
            System.Console.WriteLine("(Q) to quit");

            System.Console.Write(": ");
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.D:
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
    private void DisplayList<T>(List<T> list)
    {
        for (int i = 0; i < list.Count(); i++)
        {
            Console.WriteLine(list[i]); 
        }
    }
}