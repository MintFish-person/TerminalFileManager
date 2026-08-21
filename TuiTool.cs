using System;
using System.Collections.Generic;

namespace TuiTools
{
    public class TuiComp
    {
        public virtual void Update()
        {
            // Gets overriden
        }
    }
    public class ItemList : TuiComp
    {
        public List<string> Items { get; set; }

        public ItemList(List<string> items)
        {
            Items = items; 
        }
    
        public int focusedItem = 0;
        List<int> selectedItem = [];

        public override void Update()
        {
            Console.Clear();

            DisplayList();

            if (Console.KeyAvailable)
            {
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
                    focusedItem += InputHandler.GetDirection();
                }

                if (InputHandler.GetKey(ConsoleKey.Spacebar))
                {
                    if (!selectedItem.Contains(focusedItem))
                    {
                        selectedItem.Add(focusedItem);
                    }
                    else
                    {
                        selectedItem.Remove(focusedItem);
                    }
                }
            }

        }

        private void DisplayList()
        {
            for (int i = 0; i < Items.Count(); i++)
            {
                if (focusedItem != i)
                {
                    if (selectedItem.Contains(i))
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