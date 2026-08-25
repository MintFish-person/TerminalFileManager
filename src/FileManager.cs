using DebugTools;

public static class FileManager
{
    public static void MakeFile(string fileName)
    {
        File.Create($"{fileName}");
    }
    
    public static void JumpBack(ref string currDirectory)
    {
        List<string> dirChunks = GeneralTools.ArrayToList(currDirectory.Split('/'));
        dirChunks.RemoveAt(dirChunks.Count() - 1); // Removes the last element
        
        string newDir = "";
        for (int i = 0; i < dirChunks.Count(); i++)
        {
            newDir += "/" + dirChunks[i]; // Adds up the string, so it can be read
        }

        currDirectory = newDir;
    }

    private static void DeleteFiles(List<int> indecies, FileSystemInfo[] files)
    {
        for (int i = 0; i < indecies.Count(); i++)
        {
            files[indecies[i]].Delete();
        }
    }
    public static void DisplayDeletePrompt(List<int> indecies, FileSystemInfo[] files)
    {
        Console.Clear();

        Console.WriteLine("Do you want to delete these files ( Y / N )");
        Console.WriteLine("------------------------------------------------");
        for (int i = 0; i < indecies.Count(); i++)
        {
            Console.WriteLine($"{FormattingTools.GetIcon(files, i)} {files[indecies[i]].Name}");
        }
        Console.WriteLine("------------------------------------------------");

        Console.Write(": "); 
    switch (Console.ReadKey(true).Key)
        {
            case ConsoleKey.Y:
                DeleteFiles(indecies, files);
                break;
            case ConsoleKey.Enter:
                DeleteFiles(indecies, files);
                break;
            case ConsoleKey.N:
                break;
        }
    }

    public static int[] ConvertToInt(string[] items)
    {
        int[] intItems = new int[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            intItems[i] = Convert.ToInt32(items[i]);
        }

        return intItems;
    }
}