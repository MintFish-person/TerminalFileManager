using System;
using System.Collections.Generic;
using System.IO;

using DebugTools;

public class FileManager
{
    public List<FileInfo> Files { get ; set; } = new List<FileInfo>();

    public void DisplayList(List<FileInfo> list)
    {
        for (int i = 0; i < list.Count(); i++)
        {
            Console.WriteLine($"   |   {i + 1}. {list[i]}"); 
        }
    }
    public void DeletionMenu(List<FileInfo> fileList)
    {
        bool isDeleting = true;

        Console.Clear();

        Console.WriteLine("TIP: enter only 0 to exit");
        Console.WriteLine("=======================================================");
        Console.WriteLine("Files: ");
        Console.WriteLine("=======================================================");
        DisplayList(fileList);
        Console.WriteLine("---------------------------");

        Console.WriteLine("Write the file number, with spaces (ex: 1 2 3 4)");

        Console.Write("> ");
        string[] foo = Console.ReadLine().Split(' ');
        int[] intItems = ConvertToInt(foo);

        if (!intItems.Contains(0))
        {
            System.Console.WriteLine("Would you like to proceed? ( Y / N )");
            for (int i = 0; i < intItems.Length; i++)
            {
                Console.WriteLine(fileList[intItems[i] - 1]);
            }
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.Y:
                    DeleteFiles(intItems, fileList); 
                    break;
                case ConsoleKey.N:
                    break;
            }
        }
    }
    public void MakeMenu()
    {
        Console.WriteLine("TIP: enter only 0 to exit");
        Console.WriteLine("=======================================================");
        Console.WriteLine("Make a file");
        Console.WriteLine("=======================================================");

        Console.Write(": ");
        File.Create($"./{Console.ReadLine()}");
    }

    private void DeleteFiles(int[] indecies, List<FileInfo> files)
    {
        for (int i = 0; i < indecies.Length; i++)
        {
            files[indecies[i] - 1].Delete();
        }
    }

    public int[] ConvertToInt(string[] items)
    {
        int[] intItems = new int[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            intItems[i] = Convert.ToInt32(items[i]);
        }

        return intItems;
    }
}