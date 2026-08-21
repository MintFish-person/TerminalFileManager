using System;
using System.Collections.Generic;

namespace TuiTools
{
    public class TuiComp
    {
        public virtual void Update(ref bool isRunning)
        {
            // Gets overriden
        }
    }
    public class ItemList : TuiComp
    {
        public List<FileInfo> Items { get; set; } = [];
    
        public int focusedItem = 0;
        List<int> selectedItems = [];

        public override void Update(ref bool isRunning)
        {
            DisplayList();

            if (focusedItem == -1)
            {
                focusedItem = Items.Count() - 1;
            }
            else if (focusedItem > Items.Count() - 1) 
            {
                focusedItem = 0; 
            }
            else
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.UpArrow:
                        focusedItem -= 1;
                        break;
                    case ConsoleKey.DownArrow:
                        focusedItem += 1;
                        break;
                    case ConsoleKey.D:
                        FileManager.DisplayDeletePrompt(selectedItems, Items);
                        break;
                    case ConsoleKey.Q:
                        isRunning = false;
                        break;
                    case ConsoleKey.M:
                        System.Console.Write(": ");

                        String usrInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(usrInput))
                        {
                            FileManager.MakeFile(Console.ReadLine());
                        }
                        break;
                    case ConsoleKey.Spacebar:
                        if (!selectedItems.Contains(focusedItem))
                        {
                            selectedItems.Add(focusedItem);
                        }
                        else
                        {
                            selectedItems.Remove(focusedItem);
                        }

                        break;
                }
            }
        }

        private void DisplayList()
        {
            for (int i = 0; i < Items.Count(); i++)
            {
                if (focusedItem != i)
                {
                    if (selectedItems.Contains(i))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(Items[i]);
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine(Items[i]);
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine(Items[i]);
                    Console.ResetColor();
                }
            }   
        }
        
    }
}