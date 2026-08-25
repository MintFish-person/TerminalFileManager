using DebugTools;
using TuiTools;

/*
BUGS {
    * The dotfiles are still in the 
      FileSystemInfo[] array
}
*/

/*
To-Do {
    * Clean up the code 
      (So it isn't as messy)
}
*/

public class Main
{
    public void Run()
    {
        ItemList itemList = new ItemList();

        string currDirectory = Directory.GetCurrentDirectory();

        bool isRunning = true;
        while (isRunning)
        {
            DirectoryInfo dirInfo = new DirectoryInfo(currDirectory);
            FileSystemInfo[] infos = dirInfo.GetFileSystemInfos();

            itemList.Items = infos;

            Console.Clear();

            Console.WriteLine("File Manager");
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("(D) to delete files | (M) to make a file | (Q) to quit");
            Console.WriteLine("--------------------------------------------------------");

            itemList.Update(ref isRunning, ref currDirectory);
        }
    }
}