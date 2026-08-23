using System;
using System.IO;
using System.Threading;
using DebugTools;
using TuiTools;

/*
To-Do {
    * Make it so you can go in 
      and out of a directory
    * Clean up the code 
      (So it isn't as messy)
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
            DirectoryInfo dirInfo = new DirectoryInfo(Directory.GetCurrentDirectory());
            FileSystemInfo[] infos = dirInfo.GetFileSystemInfos();

            itemList.Items = infos;


            Console.Clear();

            Console.WriteLine("File Manager");
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("(D) to delete files | (M) to make a file | (Q) to quit");
            Console.WriteLine("--------------------------------------------------------");

            itemList.Update(ref isRunning);
        }
    }
}