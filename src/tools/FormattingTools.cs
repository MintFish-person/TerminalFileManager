using System;
using System.IO;

public static class FormattingTools
{
    public static string GetIcon(FileSystemInfo[] Items, int index)
    {
        if (Items[index].Name.Contains('.'))
        {
            if (Items[index].Extension.Contains(".txt"))
            {
                return ""; // Text file
            }
            else if (Items[index].Extension.Contains(".cs"))
            {
                return ""; // C# file
            }
            return ""; // Normal file icon
        }
        else
        {
            if (File.Exists(Items[index].Name))
            {
                return ""; // Normal file icon 
            }
            else
            {
                return "󰉋"; // Folder icon
            }
        }
    }
    public static void TextHighlight(FileSystemInfo[] Items, List<int> selectedItems, string icon, int index, int focusedItem)
    {
                    if (focusedItem != index)
                    {
                        if (selectedItems.Contains(index))
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"{icon} {Items[index].Name}");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine($"{icon} {Items[index].Name}");
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine($"{icon} {Items[index].Name}");
                        Console.ResetColor();
                    }
    }
}