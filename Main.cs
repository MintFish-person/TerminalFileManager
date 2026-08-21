using System;
using System.IO;
using System.Threading;
using DebugTools;
using TuiTools;

/*
To-Do {
    * [ NONE ]
}
*/

public class Main
{
    public void Run()
    {
        ItemList itemList = new ItemList();

        bool isRunning = true;
        while (isRunning)
        {
            string?[] stringFiles = Directory.GetFiles(Directory.GetCurrentDirectory())
                                             .Select(Path.GetFileName)
                                             .ToArray();
            itemList.Items = GetFileInfos(stringFiles);


            Console.Clear();

            Console.WriteLine("File Manager");
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("(D) to delete files | (M) to make a file | (Q) to quit");
            Console.WriteLine("--------------------------------------------------------");

            itemList.Update(ref isRunning);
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